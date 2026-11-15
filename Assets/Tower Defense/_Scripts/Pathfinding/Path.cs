using UnityEngine;

public class Path : MonoBehaviour
{
    public Transform[] waypoints { get; private set; }

    private void Awake()
    {
        waypoints = new Transform[transform.childCount];
        for (int i = 0; i < waypoints.Length; i++)
             waypoints[i] = transform.GetChild(i);
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        for (int i = 0; i < transform.childCount - 1; i++)
            Gizmos.DrawLine(transform.GetChild(i).position, transform.GetChild(i + 1).position);
    }
}
