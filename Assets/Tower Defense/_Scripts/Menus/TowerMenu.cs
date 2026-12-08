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

    private readonly List<Tower> towers = new List<Tower>();

    private Tower loadedTower;
    private GameObject menu;

    [SerializeField] private TMP_Dropdown targetingDropdown;

    [SerializeField] private AudioClip sellTowerSFX, upgradeTowerSFX, openMenuSFX;
    private void OnEnable()
    {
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
        AudioManager.Instance.PlayEffect(openMenuSFX, 1, 0.9f, 1.1f);

        if (currentTower == null) return;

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

        towerNameText.text = loadedTower._currentData.TowerName;
        GameObject boxA = upgradeAText.transform.parent.gameObject;
        GameObject boxB = upgradeBText.transform.parent.gameObject;

        bool isBase = loadedTower.MyTowerRank == TowerRank.Base;
        bool hasUpgradeA = isBase && loadedTower.MyTowerData.Count > 1;
        bool hasUpgradeB = isBase && loadedTower.MyTowerData.Count > 2;

        boxA.SetActive(hasUpgradeA);
        if (hasUpgradeA)
        {
            upgradeAText.text = loadedTower.MyTowerData[1].TowerName;
            upgradeACostText.text = loadedTower.MyTowerData[1].TowerCost.ToString();
        }

        boxB.SetActive(hasUpgradeB);
        if (hasUpgradeB)
        {
            upgradeBText.text = loadedTower.MyTowerData[2].TowerName;
            upgradeBCostText.text = loadedTower.MyTowerData[2].TowerCost.ToString();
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
    /// </summary>
    public void UpgradeTower(int rank)
    {
        if (loadedTower == null) return;
        if (rank < 0 || rank >= loadedTower.MyTowerData.Count) return;

        TowerData upgradeData = loadedTower.MyTowerData[rank];
        if (GameManager.Instance.playerMoney < upgradeData.TowerCost) return;

        GameManager.Instance.ChangeValue("Money", -upgradeData.TowerCost);
        loadedTower.ChangeTowerRank((TowerRank)rank);

        AudioManager.Instance.PlayEffect(upgradeTowerSFX);

        CloseTower();
    }

    public void SellTower()
    {
        if (loadedTower == null) return;

        int spent = loadedTower.MyTowerData[0].TowerCost;
        if (loadedTower.MyTowerRank != TowerRank.Base) spent += loadedTower._currentData.TowerCost;

        GameManager.Instance.ChangeValue("Money", spent / 2);

        AudioManager.Instance.PlayEffect(sellTowerSFX);

        Tower soldTower = loadedTower;
        CloseTower();
        Destroy(soldTower.gameObject);
    }

    /// <summary>
    /// Called by the targeting buttons: 0 First, 1 Last, 2 Strongest, 3 Weakest, 4 Passive.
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
}