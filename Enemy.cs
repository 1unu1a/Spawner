using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;

    private Rigidbody _rigidbody;
    private Vector3 _moveDirection;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Init(Vector3 direction)
    {
        _moveDirection = direction.normalized;
    }

    private void FixedUpdate()
    {
        _rigidbody.MovePosition(transform.position + _moveDirection * (moveSpeed * Time.fixedDeltaTime));
    }
}