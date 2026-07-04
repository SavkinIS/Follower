using UnityEngine;

public class FollowerRotator : MonoBehaviour
{
    private const float MinDirectionSqrMagnitude = 0.001f;
    
    [SerializeField] private Transform _target;
    [SerializeField] private float _rotationSpeed = 5f;
    
    private Transform _transform;

    private void Awake()
    {
        _transform = transform;
    }

    private void Update()
    {
        Vector3 direction = _target.position - _transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > MinDirectionSqrMagnitude)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            _transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                _rotationSpeed * Time.deltaTime);
        }
    }
}