using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer),typeof(CircleCollider2D),typeof(ParticleSystem))]
public abstract class Tower : MonoBehaviour
{  
    [SerializeField] private TowerData _towerData;
    public TowerData MyTowerData => _towerData;

    [SerializeField] private TargetingPriority _targetingPriority;
    
    private List<Enemy> _enemiesInRange = new List<Enemy>();

    private Enemy _towerTarget;

    private CircleCollider2D _circleCollider;

    private bool _canAttack = true;

    private void OnEnable()
    {
        _circleCollider = GetComponent<CircleCollider2D>();
        _circleCollider.radius = MyTowerData.TowerRange;
    }

    private void Attack()
    {
        _canAttack = false;
        PickTarget();
        AttackPattern(_towerTarget);
        AudioManager.Instance.PlayEffect(_towerData.TowerAttackSFX, 1, 0.9f, 1.1f);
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
        yield return new WaitForSeconds(_towerData.TowerFireRate);
        _canAttack = true;
    }


    /// <summary>
    /// If the tower has a deploy ability, this function will handle it.
    /// </summary>
    public virtual void OnDeploy() { }

    /// <summary>
    /// Specific attack pattern for the tower.
    /// </summary>
    protected abstract void AttackPattern(Enemy target);

    /// <summary>
    /// If the tower has a passive ability, this function will handle it.
    /// </summary>
    /// <returns></returns>
    public virtual IEnumerator Passive() { yield break; }
}

public enum TargetingPriority
{
    First,
    Last,
    Strongest,
    Weakest,
    Passive
}
