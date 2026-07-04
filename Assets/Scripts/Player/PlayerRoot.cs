using UnityEngine;

namespace Player
{
    public class PlayerRoot : MonoBehaviour
    {
        [SerializeField] private CharacterMover _mover;
        [SerializeField] private CharacterRotator characterRotator;
        [SerializeField] private Jumper _jumper;

        private InputService _input = null;

        private void OnEnable()
        {
            if (_input != null)
            {
                _input.Enable();
                _input.Subscribe();
            }
        }

        private void Awake()
        {
            _input = new InputService(_mover, characterRotator, _jumper);
            _jumper.Initialize(_mover);
            _input.Subscribe();
        }

        private void OnDisable()
        {
            _input.UnSubscribe();
            _input.Disable();
        }
    }
}