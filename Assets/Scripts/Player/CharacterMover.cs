using UnityEngine;

public class CharacterMover : MonoBehaviour
{
    private const float GroundStickVelocity = -2f;
    
    [SerializeField] private CharacterController _characterController;
        
    [SerializeField] private float _forwardVelocity = 7;
    [SerializeField] private float _backVelocity = 5;
    [SerializeField] private float _strafeVelocity = 6;

    private Vector3 _moveDirection;
    private float _verticalVelocity;
    private Transform _transform;

    private void Awake()
    {
        _transform = transform;
    }

    private void Update()
    {
        if (_characterController.isGrounded)
        {
            if (_verticalVelocity < 0f)
                _verticalVelocity = GroundStickVelocity;
        }
        else
        {
            _verticalVelocity += Physics.gravity.y * Time.deltaTime;
        }
        
        Vector3 movement = _transform.TransformDirection(_moveDirection);
        movement.y = _verticalVelocity;
        
        _characterController.Move(movement * Time.deltaTime);
    }

    public void SetDirection(Vector3 direction)
    {
        Vector3 moveDirection = direction.normalized;

        if (moveDirection.z < 0)
            moveDirection.z *= _backVelocity;
        else if (moveDirection.z > 0)
            moveDirection.z *= _forwardVelocity;

        moveDirection.x *= _strafeVelocity;
            
        _moveDirection = moveDirection;
    }

    public void AddVerticalVelocity(float jump)
    {
        if (_characterController.isGrounded)
            _verticalVelocity =  Mathf.Sqrt(jump * Physics.gravity.y);
    }
}