using UnityEngine;

public class Jumper : MonoBehaviour
{
    private const float JumpVelocityFactor = 2f;
    
    [SerializeField] private float _jumpHeight = 3;
    
    private CharacterMover _mover;

    public void Initialize(CharacterMover characterMover)
    {
        _mover = characterMover;
    }
    
    public void Jump()
    {
        _mover.AddVerticalVelocity(_jumpHeight * -JumpVelocityFactor);
    }
}