using UnityEngine;

public class CharacterRotator : MonoBehaviour
{
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _sensitivity = 150f;
    [SerializeField] private float _minAngle = -85f;
    [SerializeField] private float _maxAngle = 85f;
    
    private float _pitch;
    private Transform _transform;

    private void Awake()
    {
        _transform = transform;
    }
    
    public void SetDirection(Vector2 direction)
    {
        _transform.Rotate(Vector3.up, direction.x * _sensitivity * Time.deltaTime);
        _pitch -= direction.y * _sensitivity * Time.deltaTime;
        _pitch = Mathf.Clamp(_pitch, _minAngle, _maxAngle);
        
        _cameraTransform.localRotation = Quaternion.Euler(_pitch, 0, 0);
    }
}