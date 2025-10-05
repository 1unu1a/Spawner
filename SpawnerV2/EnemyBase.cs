using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyBase : MonoBehaviour
{
    [SerializeField] protected float moveSpeed = 3f;

    protected Rigidbody _rigidbody;
    protected Transform _target;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public virtual void Init(Transform target)
    {
        _target = target;
    }

    private void FixedUpdate()
    {
        if (_target == null)
        {
            return;
        }

        Vector3 direction = (_target.position - transform.position).normalized;
        _rigidbody.MovePosition(transform.position + direction * (moveSpeed * Time.fixedDeltaTime));
    }
}