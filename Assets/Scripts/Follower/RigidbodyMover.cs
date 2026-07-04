using UnityEngine;

public class RigidbodyMover : MonoBehaviour
{
    [SerializeField]  private Rigidbody _rigidbody;
    [SerializeField] private float _speed;
    [SerializeField] private Transform  _target;
    
    private Transform _transform;

    private void Awake()
    {
        _transform = transform;
    }
    
    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        _rigidbody.velocity =
            _transform.forward * _speed +
            Vector3.up * _rigidbody.velocity.y;
    }
}