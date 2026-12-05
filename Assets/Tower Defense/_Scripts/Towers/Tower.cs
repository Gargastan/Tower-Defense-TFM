using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer),typeof(CircleCollider2D),typeof(ParticleSystem))]
public abstract class Tower : MonoBehaviour
{  
    [SerializeField] private List<TowerData> _towerData;
    public List<TowerData> MyTowerData => _towerData;

    public TowerData _currentData { get; private set; }

    [SerializeField] protected TargetingPriority _targetingPriority;

    private TowerRank _myTowerRank;
    public TowerRank MyTowerRank => _myTowerRank;

    protected List<Enemy> _enemiesInRange = new List<Enemy>();

    protected Enemy _towerTarget;

    protected CircleCollider2D _circleCollider;

    private bool _canAttack = true;


    private void OnEnable()
    {
        _circleCollider = GetComponent<CircleCollider2D>();
        ChangeTowerRank(TowerRank.Base);
    }

    private void Attack()
    {
        _canAttack = false;
        PickTarget();
        AttackPattern(_towerTarget);
        AudioManager.Instance.PlayEffect(_currentData.TowerAttackSFX, 1, 0.9f, 1.1f);
        StartCoroutine(TowerAttackCooldown());
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        _enemiesInRange.Add(collider.GetComponentInParent<Enemy>());
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        _enemiesInRange.Remove(collision.GetComponentInParent<Enemy>());
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!_canAttack) return;

        Attack();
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
                _towerTarget = _enemiesInRange[_enemiesInRange.Count-1];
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
        yield return new WaitForSeconds(_currentData.TowerFireRate);
        _canAttack = true;
    }

    public void ChangeTowerRank(TowerRank rank)
    {
        _myTowerRank = rank;
        _currentData = MyTowerData[(int)_myTowerRank];
        _circleCollider.radius = _currentData.TowerRange;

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
