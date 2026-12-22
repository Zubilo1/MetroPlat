using UnityEngine;

namespace DSTULearn
{
    public class PlayerAttack : DebugMonoBehaivor
    {
        [SerializeField] private float _distance = 0.5f;


        [SerializeField] private ContactFilter2D _contactFilter = new ContactFilter2D();

        [Header("Refs")]
        [SerializeField] private Collider2D _collider;
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private Animator _animator;
        [SerializeField] private AttackLogicMeele _attackLogicMeele;

        //Input
        private bool _inputAttack => _playerInput.InputAttack;



        private void Awake()
        {
            if (_playerInput == null)
            {
                _playerInput = GetComponentInParent<PlayerInput>();
            }
        }

        private void Update()
        {
            if (_inputAttack)
            {
                _animator.SetTrigger(_attackLogicMeele.AnimAttackParamHash);
            }

        }

        public void Attack()
        {
            _attackLogicMeele.Attack(_collider, _contactFilter, _distance);
        }
    }
}
