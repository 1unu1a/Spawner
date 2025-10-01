using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    private Vector3 _direction;

    public void SetDirection(Vector3 dir)
    {
        _direction = dir.normalized;
    }

    private void Update()
    {
        transform.position += _direction * moveSpeed * Time.deltaTime;
    }
}