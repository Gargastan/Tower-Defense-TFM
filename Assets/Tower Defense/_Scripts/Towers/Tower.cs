using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D), typeof(ParticleSystem))]
public abstract class Tower : MonoBehaviour
{
    [SerializeField] private List<TowerData> _towerData;
    public List<TowerData> MyTowerData => _towerData;

    public TowerData _currentData { get; private set; }

    [SerializeField] protected TargetingPriority _targetingPriority;
    public TargetingPriority MyTargetingPriority => _targetingPriority;

    private TowerRank _myTowerRank;
    public TowerRank MyTowerRank => _myTowerRank;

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
    }

    private void OnEnable()
    {
        towerAttackRange = GetComponent<CircleCollider2D>();
        ChangeTowerRank(TowerRank.Base);
    }

    private void Start()
    {
        if (upgradeButton != null) upgradeButton.onClick.AddListener(OpenUpgradeMenu);

        Canvas canvas = GetComponentInChildren<Canvas>(true);
        //if (canvas != null && canvas.worldCamera == null) canvas.worldCamera = Camera.main;

        if (TowerMenu.Instance != null) TowerMenu.Instance.RegisterTower(this);
    }

    private void OnDestroy()
    {
        if (upgradeButton != null) upgradeButton.onClick.RemoveListener(OpenUpgradeMenu);
        if (TowerMenu.Instance != null) TowerMenu.Instance.UnregisterTower(this);
    }

    private void Attack()
    {
        _canAttack = false;

        _enemiesInRange.RemoveAll(enemy => enemy == null);

        if (_targetingPriority != TargetingPriority.Passive && _enemiesInRange.Count == 0) return;

        PickTarget();
        AttackPattern(_towerTarget);
        AudioManager.Instance.PlayEffect(_currentData.TowerAttackSFX, 1, 0.9f, 1.1f);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        Enemy enemy = collider.GetComponentInParent<Enemy>();
        if (enemy != null) _enemiesInRange.Add(enemy);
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

    public void ChangeTowerRank(TowerRank rank)
    {
        _myTowerRank = rank;
        _currentData = MyTowerData[(int)_myTowerRank];
        towerAttackRange.radius = _currentData.TowerRange;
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

public enum TowerRank
{
    Base = 0,
    First = 1,
    Second = 2,
    Third = 3,
    Fourth = 4
}