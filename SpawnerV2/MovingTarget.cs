using UnityEngine;

public class MovingTarget : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float reachThreshold = 0.2f;

    private int _currentIndex = 0;

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform targetPoint = waypoints[_currentIndex];
        transform.position = Vector3.MoveTowards(transform.position, targetPoint.position,
            moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPoint.position) <= reachThreshold)
        {
            _currentIndex = (_currentIndex + 1) % waypoints.Length;
        }
    }
}