using System.Collections;
using UnityEngine;

public class GhostBehaviour : Enemy
{

    /// <summary>
    /// Pulses the ghost's sprite renderer to create a ghostly effect.
    /// </summary>
    /// <returns></returns>
    private IEnumerator GhostEffect()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) yield break;

        while (true)
        {
            Color color = spriteRenderer.color;
            color.a = Mathf.PingPong(Time.time, 1f);
            spriteRenderer.color = color;
            yield return null;
        }
    }

    protected override void OnSpawn()
    {
        StartCoroutine(GhostEffect());
    }

    /// <summary>
    /// 20% chance to teleport to the next waypoint when taking damage
    /// </summary>
    /// <param name="damage">The amount of damage taken</param>
    protected override void OnDamage(float damage)
    {
        if (Random.Range(0, 10) < 2)
        {
            var waypoints = currentPath.waypoints;
            if (currentWaypointIndex >= waypoints.Length - 1) return;

            transform.position = waypoints[currentWaypointIndex].position;
            currentWaypointIndex++;
        }
    }
}
