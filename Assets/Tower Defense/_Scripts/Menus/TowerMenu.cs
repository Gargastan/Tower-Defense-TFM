using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TowerMenu : StaticInstance<TowerMenu>
{
    [SerializeField] private TMP_Text towerNameText, upgradeAText, upgradeBText, upgradeACostText, upgradeBCostText;

    [Tooltip("Icon on a tower's button while its menu is closed.")]
    [SerializeField] private Sprite upgradeSprite;
    [Tooltip("Icon on a tower's button while its menu is open.")]
    [SerializeField] private Sprite exitUpgradeSprite;

    // Every tower currently in the level. Towers add and remove themselves.
    private readonly List<Tower> towers = new List<Tower>();
    public IReadOnlyList<Tower> Towers => towers;

    private Tower loadedTower;
    private GameObject menu;

    [SerializeField] private TMP_Dropdown targetingDropdown;

    [SerializeField] private AudioClip sellTowerSFX, upgradeTowerSFX, openMenuSFX;

    private void OnEnable()
    {
        // The panel is the first child. This object must stay active so Instance gets set.
        menu = transform.GetChild(0).gameObject;

        targetingDropdown.ClearOptions();
        targetingDropdown.AddOptions(new List<string>(System.Enum.GetNames(typeof(TargetingPriority))));
    }

    public void RegisterTower(Tower tower)
    {
        if (!towers.Contains(tower)) towers.Add(tower);
    }

    public void UnregisterTower(Tower tower)
    {
        towers.Remove(tower);
        if (tower == loadedTower) CloseTower();
    }

    /// <summary>
    /// Opens the menu for the given tower. Clicking the same tower again closes it;
    /// clicking a different tower switches the menu to that one.
    /// </summary>
    public void OpenTower(Tower currentTower)
    {
        if (currentTower == null) return;

        AudioManager.Instance.PlayEffect(openMenuSFX, 1, 0.9f, 1.1f);

        bool isOpen = menu.activeSelf && loadedTower != null;

        if (isOpen && currentTower == loadedTower)
        {
            CloseTower();
            return;
        }

        if (isOpen) CloseTower();

        loadedTower = currentTower;

        foreach (Tower tower in towers)
            if (tower != null) tower.SetUpgradeButtonVisible(tower == loadedTower);
        loadedTower.SetUpgradeButtonSprite(exitUpgradeSprite);

        // Fill in the menu.
        towerNameText.text = loadedTower.MyTowerData.TowerName;
        GameObject boxA = upgradeAText.transform.parent.gameObject;
        GameObject boxB = upgradeBText.transform.parent.gameObject;

        Tower upgradeA = GetUpgrade(loadedTower, 0);
        Tower upgradeB = GetUpgrade(loadedTower, 1);

        boxA.SetActive(upgradeA != null);
        if (upgradeA != null)
        {
            upgradeAText.text = upgradeA.MyTowerData.TowerName;
            upgradeACostText.text = upgradeA.MyTowerData.TowerCost.ToString();
        }

        boxB.SetActive(upgradeB != null);
        if (upgradeB != null)
        {
            upgradeBText.text = upgradeB.MyTowerData.TowerName;
            upgradeBCostText.text = upgradeB.MyTowerData.TowerCost.ToString();
        }

        targetingDropdown.SetValueWithoutNotify((int)loadedTower.MyTargetingPriority);

        menu.SetActive(true);
    }

    /// <summary>
    /// Closes the menu and restores every tower's button. Every way of closing goes through here.
    /// </summary>
    public void CloseTower()
    {
        if (loadedTower != null) loadedTower.SetUpgradeButtonSprite(upgradeSprite);

        foreach (Tower tower in towers)
            if (tower != null) tower.SetUpgradeButtonVisible(true);

        loadedTower = null;
        menu.SetActive(false);
    }

    /// <summary>
    /// Called by the upgrade buttons: 1 for upgrade A, 2 for upgrade B.
    /// Replaces the tower with the chosen upgrade prefab, which brings its own behaviour script and data.
    /// </summary>
    public void UpgradeTower(int upgradeNumber)
    {
        if (loadedTower == null) return;

        Tower upgradePrefab = GetUpgrade(loadedTower, upgradeNumber - 1);
        if (upgradePrefab == null) return;

        int cost = upgradePrefab.MyTowerData.TowerCost;
        if (GameManager.Instance.playerMoney < cost) return;

        GameManager.Instance.ChangeValue("Money", -cost);

        Tower oldTower = loadedTower;
        CloseTower();

        Tower newTower = Instantiate(upgradePrefab, oldTower.transform.position, oldTower.transform.rotation, oldTower.transform.parent);

        newTower.SetTotalSpent(oldTower.TotalSpent + cost);
        newTower.ChangeTowerTargeting(oldTower.MyTargetingPriority); // Ignored if the new tower can't use it.

        AudioManager.Instance.PlayEffect(upgradeTowerSFX);

        Destroy(oldTower.gameObject);
    }

    /// <summary>
    /// Sells the tower for half of everything spent on it (build cost + upgrades).
    /// </summary>
    public void SellTower()
    {
        if (loadedTower == null) return;

        GameManager.Instance.ChangeValue("Money", loadedTower.TotalSpent / 2);

        AudioManager.Instance.PlayEffect(sellTowerSFX);

        Tower soldTower = loadedTower;
        CloseTower();
        Destroy(soldTower.gameObject);
    }

    /// <summary>
    /// Called by the targeting dropdown: 0 First, 1 Last, 2 Strongest, 3 Weakest, 4 Passive.
    /// </summary>
    public void ChangeTargeting(int priorityIndex)
    {
        if (loadedTower == null) return;
        if (!System.Enum.IsDefined(typeof(TargetingPriority), priorityIndex)) return;

        if (!loadedTower.ChangeTowerTargeting((TargetingPriority)priorityIndex))
        {
            Debug.Log($"{loadedTower.name} can't use {(TargetingPriority)priorityIndex} targeting.");
            targetingDropdown.SetValueWithoutNotify((int)loadedTower.MyTargetingPriority);
        }
    }

    /// <summary>
    /// Returns the tower's upgrade prefab at the given index, or null if there isn't one.
    /// </summary>
    private Tower GetUpgrade(Tower tower, int index)
    {
        if (tower.MyUpgrades == null || index < 0 || index >= tower.MyUpgrades.Count) return null;
        return tower.MyUpgrades[index];
    }
}