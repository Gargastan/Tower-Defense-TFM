using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D), typeof(ParticleSystem))]
public abstract class Tower : MonoBehaviour
{
    [Tooltip("This tower's own stats: name, sprite, damage, range, fire rate, cost...")]
    [SerializeField] private TowerData _towerData;
    public TowerData MyTowerData => _towerData;

    [Tooltip("Prefabs this tower can be upgraded into (upgrade A, upgrade B). Leave empty if it can't be upgraded.")]
    [SerializeField] private List<Tower> _upgrades;
    public List<Tower> MyUpgrades => _upgrades;

    public TowerData _currentData => _towerData;

    [SerializeField] protected TargetingPriority _targetingPriority;
    public TargetingPriority MyTargetingPriority => _targetingPriority;

    // Money spent on this tower so far (build cost + every upgrade). Used for the sell refund.
    public int TotalSpent { get; private set; }

    protected List<Enemy> _enemiesInRange = new List<Enemy>();

    protected Enemy _towerTarget;

    protected CircleCollider2D towerAttackRange;

    private bool _canAttack = false;

    private bool _isPassiveTower;

    private Button upgradeButton;
    public Button UpgradeButton => upgradeButton;


    private void Awake()
    {
        upgradeButton = GetComponentInChildren<Button>(true);
        _isPassiveTower = _targetingPriority == TargetingPriority.Passive;

        towerAttackRange = GetComponent<CircleCollider2D>();

        if (_towerData == null)
        {
            Debug.LogError($"{name} has no TowerData assigned.", this);
            return;
        }

        towerAttackRange.radius = _towerData.TowerRange;

        if (_towerData.TowerSprite != null) GetComponent<SpriteRenderer>().sprite = _towerData.TowerSprite;

        TotalSpent = _towerData.TowerCost;
    }

    private void Start()
    {
        if (upgradeButton != null) upgradeButton.onClick.AddListener(OpenUpgradeMenu);

        if (TowerMenu.Instance != null) TowerMenu.Instance.RegisterTower(this);
    }

    private void OnDestroy()
    {
        if (upgradeButton != null) upgradeButton.onClick.RemoveListener(OpenUpgradeMenu);
        if (TowerMenu.Instance != null) TowerMenu.Instance.UnregisterTower(this);
    }

    /// <summary>
    /// Sets how much money has been spent on this tower in total (used for the sell refund).
    /// </summary>
    public void SetTotalSpent(int amount)
    {
        TotalSpent = amount;
    }

    private bool IsValidTarget(Enemy enemy)
    {
        if (enemy == null || !enemy.gameObject.activeInHierarchy) return false;

        Collider2D enemyCollider = enemy.GetComponent<Collider2D>();
        return enemyCollider != null && towerAttackRange.Distance(enemyCollider).isOverlapped;
    }

    private void Attack()
    {
        _canAttack = false;

        _enemiesInRange.RemoveAll(enemy => !IsValidTarget(enemy));

        if (_targetingPriority != TargetingPriority.Passive && _enemiesInRange.Count == 0) return;

        PickTarget();
        AttackPattern(_towerTarget);

        AudioManager.Instance.PlayEffect(_currentData.TowerAttackSFX, 1, 0.9f, 1.1f);

    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        Enemy enemy = collider.GetComponentInParent<Enemy>();
        if (enemy != null && !_enemiesInRange.Contains(enemy)) _enemiesInRange.Add(enemy);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponentInParent<Enemy>();
        if (enemy != null) _enemiesInRange.Remove(enemy);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!_canAttack)
        {
            _canAttack = true;
            StartCoroutine(TowerAttackCooldown());
        }
    }

    /// <summary>
    /// Called by the tower's world-space button. Opens this tower's menu, or closes it if it's already open.
    /// </summary>
    public void OpenUpgradeMenu()
    {
        TowerMenu.Instance.OpenTower(this);
    }

    /// <summary>
    /// Swaps the upgrade button's icon (open / close).
    /// </summary>
    public void SetUpgradeButtonSprite(Sprite sprite)
    {
        if (upgradeButton != null && sprite != null) upgradeButton.image.sprite = sprite;
    }

    /// <summary>
    /// Shows or hides the tower's upgrade button.
    /// </summary>
    public void SetUpgradeButtonVisible(bool visible)
    {
        if (upgradeButton != null) upgradeButton.gameObject.SetActive(visible);
    }

    private void PickTarget()
    {
        switch (_targetingPriority)
        {
            case TargetingPriority.Passive:
                _towerTarget = null;
                break;
            case TargetingPriority.First:
                _towerTarget = _enemiesInRange[0];
                break;
            case TargetingPriority.Last:
                _towerTarget = _enemiesInRange[_enemiesInRange.Count - 1];
                break;
            case TargetingPriority.Strongest:
                throw new NotImplementedException("Strongest targeting priority is not implemented yet.");
            //break;
            case TargetingPriority.Weakest:
                throw new NotImplementedException("Weakest targeting priority is not implemented yet.");
                //break;
        }
    }

    private IEnumerator TowerAttackCooldown()
    {
        yield return new WaitForSeconds(1f / _currentData.TowerFireRate);
        Attack();
    }

    /// <summary>
    /// Changes how the tower picks its target. Refuses modes that would break the tower.
    /// </summary>
    /// <returns>True if the targeting was changed.</returns>
    public bool ChangeTowerTargeting(TargetingPriority target)
    {
        if (target == TargetingPriority.Strongest || target == TargetingPriority.Weakest) return false;

        if (_isPassiveTower != (target == TargetingPriority.Passive)) return false;

        _targetingPriority = target;
        return true;
    }

    /// <summary>
    /// If the tower has a deploy ability, this function will handle it.
    /// </summary>
    protected virtual void OnDeploy() { }

    /// <summary>
    /// Specific attack pattern for the tower.
    /// </summary>
    protected abstract void AttackPattern(Enemy target);

    /// <summary>
    /// If the tower has a passive ability, this function will handle it.
    /// </summary>
    /// <returns></returns>
    protected virtual IEnumerator Passive() { yield break; }
}

public enum TargetingPriority
{
    First,
    Last,
    Strongest,
    Weakest,
    Passive
}