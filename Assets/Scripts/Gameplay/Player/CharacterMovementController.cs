using System;
using LevelComponents;
using UnityEngine;

namespace PlayerControl
{
    public class CharacterMovementController : MonoBehaviour
    {
        [Header("Components")] [SerializeField]
        private CharacterController _controller;

        [SerializeField] private Transform _modelTransform;

        [Header("Movement Settings")] [SerializeField]
        private float _runSpeed = 5f;

        [SerializeField] private float _walkSpeed = 4f;
        [SerializeField] private float _idleSpeed = 1.5f;

        [SerializeField] private float _speedMultiplier = 2.5f;
        [SerializeField] private float _jumpVelocity = 10f;
        [SerializeField] private float _gravityMultiplier = 2f;
        [SerializeField] private float _rotationSpeed = 10f;
        [SerializeField] private int _maxAirJumps = 1;
        [Header("Ceiling Hit Impact")] 
        [SerializeField] private float _minimumCeilingHitSpeed = 2.5f;

        [SerializeField] private float _ceilingHitDownwardVelocity = 5.5f;
        [SerializeField] private float _ceilingHitHorizontalDamping = 0.65f;
        [SerializeField] private float _ceilingHitAirControlMultiplier = 0.35f;
        [SerializeField] private float _ceilingHitControlLockDuration = 0.18f;
        [SerializeField] private float _ceilingHitImpactFadeDuration = 0.35f;
        [SerializeField] private float _bonusCubeHitNormalThreshold = -0.5f;

        [Header("Respawn data")] [SerializeField]
        private Vector3 _initialPosition = new Vector3(0f, 0f, 0f);

        private Vector3 _velocity;
        private bool _isGrounded = true;
        private int _airJumpsUsed = 0;
        private float _speed;
        private float _moveDirection;
        private CharacterGait _currentGait;
        private float _strafeDirectionX = 0f;
        private float _strafeDirectionZ = 1f;
        private bool _isWalking = false;
        private bool _isStopped = true;
        private bool _movementInputHeld = false;
        private float _ceilingHitControlTimer;
        private float _ceilingHitImpactTimer;
        private float _ceilingHitImpactStrength;

        private const float Epsilon = 0.01f;
        private static readonly Quaternion Right = Quaternion.Euler(0f, 90f, 0f);
        private static readonly Quaternion Left = Quaternion.Euler(0f, -90f, 0f);
        private const float GravityConstant = -9.8f;
        private const float IdleGravityConstant = -0.98f;

        public event Action AirJumpPerformed;
        public event Action<float> CeilingHitImpactPerformed;

        public CharacterAnimationState AnimationState => new CharacterAnimationState
        {
            MoveSpeed = _speed,
            CurrentGait = _currentGait,
            IsGrounded = _isGrounded,
            StrafeDirectionX = _strafeDirectionX,
            StrafeDirectionZ = _strafeDirectionZ,
            IsStrafing = 0f,
            IsWalking = _isWalking,
            IsStopped = _isStopped,
            MovementInputHeld = _movementInputHeld,
            CeilingImpactWeight = CeilingImpactWeight,
            IsCeilingImpacting = CeilingImpactWeight > Epsilon
        };

        public float CeilingImpactWeight
        {
            get
            {
                if (_ceilingHitImpactTimer <= 0f)
                    return 0f;

                float fade = Mathf.Clamp01(_ceilingHitImpactTimer / _ceilingHitImpactFadeDuration);
                return _ceilingHitImpactStrength * fade;
            }
        }

        public void CalculateMoveDirection(float horizontalMove)
        {
            TickCeilingHitImpact();

            float controlMultiplier = _ceilingHitControlTimer > 0f ? _ceilingHitAirControlMultiplier : 1f;
            float targetMoveDirection = horizontalMove * controlMultiplier;

            float smoothing = Mathf.Abs(horizontalMove) < Epsilon ?
                _speedMultiplier * 3f : _speedMultiplier;
            _moveDirection = Mathf.Lerp(_moveDirection, targetMoveDirection,
                Mathf.Min(Time.deltaTime * smoothing, 1f));

            _movementInputHeld = Mathf.Abs(_moveDirection) > Epsilon;
            _velocity.x = _moveDirection * _runSpeed;
            _speed = Mathf.Abs(_velocity.x);
            CalculateGait();
        }

        public void CalculateGait()
        {
            if (_speed < _idleSpeed)
            {
                _currentGait = CharacterGait.Idle;
            }
            else if (_speed < _walkSpeed)
            {
                _currentGait = CharacterGait.Walk;
            }
            else
            {
                _currentGait = CharacterGait.Run;
            }
        }

        public void CheckIfStopped()
        {
            _isStopped = Mathf.Abs(_moveDirection) < Epsilon && _speed < 0.5f;
            _isWalking = !_isStopped && _isGrounded;
        }

        public void FaceMoveDirection()
        {
            if (_modelTransform == null)
                return;

            if (Mathf.Abs(_moveDirection) > Epsilon && Mathf.Abs(_velocity.x) > Epsilon)
            {
                _modelTransform.localRotation = Quaternion.Slerp(_modelTransform.localRotation,
                    _velocity.x > 0 ? Right : Left, _rotationSpeed * Time.deltaTime);
            }
        }

        public bool TryJump()
        {
            if (_isGrounded)
            {
                Jump();
                return true;
            }

            if (_airJumpsUsed < _maxAirJumps)
            {
                _airJumpsUsed++;
                Jump();
                AirJumpPerformed?.Invoke();
                return true;
            }

            return false;
        }

        private void Jump()
        {
            _velocity.y = _jumpVelocity;
            _isGrounded = false;
        }

        public bool ApplyGravity()
        {
            _velocity.y = _isGrounded
                ? IdleGravityConstant
                : Mathf.Max(_velocity.y + GravityConstant * _gravityMultiplier * Time.deltaTime, GravityConstant);
            return _velocity.y < Epsilon;
        }

        public void Move()
        {
            CollisionFlags flags = _controller.Move(_velocity * Time.deltaTime);
            _isGrounded = (flags & CollisionFlags.Below) != 0;
            if (_isGrounded)
                _airJumpsUsed = 0;

            if ((flags & CollisionFlags.Above) != 0 && _velocity.y > 0f)
                ApplyCeilingHitImpact();
        }

        public void Respawn()
        {
            _controller.enabled = false;
            _modelTransform.position = _initialPosition;
            _controller.enabled = true;
            _velocity = Vector3.zero;
            _airJumpsUsed = 0;
            _moveDirection = 0f;
            _speed = 0f;
            _ceilingHitControlTimer = 0f;
            _ceilingHitImpactTimer = 0f;
            _ceilingHitImpactStrength = 0f;
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (_velocity.y < _minimumCeilingHitSpeed || hit.normal.y > _bonusCubeHitNormalThreshold)
                return;

            if (!hit.collider.TryGetComponent(out BonusCubeComponent bonusCube))
                bonusCube = hit.collider.GetComponentInParent<BonusCubeComponent>();

            if (bonusCube != null)
                bonusCube.HitFromBelow();
        }

        private void ApplyCeilingHitImpact()
        {
            float upwardSpeed = _velocity.y;
            float impactStrength = Mathf.InverseLerp(_minimumCeilingHitSpeed, _jumpVelocity, upwardSpeed);

            if (impactStrength <= 0f)
            {
                _velocity.y = 0f;
                return;
            }

            _velocity.y = -_ceilingHitDownwardVelocity * impactStrength;
            _velocity.x *= 1f - _ceilingHitHorizontalDamping * impactStrength;
            _moveDirection *= 1f - _ceilingHitHorizontalDamping * impactStrength;

            _ceilingHitControlTimer =
                Mathf.Max(_ceilingHitControlTimer, _ceilingHitControlLockDuration * impactStrength);
            _ceilingHitImpactTimer = _ceilingHitImpactFadeDuration;
            _ceilingHitImpactStrength = impactStrength;

            CeilingHitImpactPerformed?.Invoke(impactStrength);
        }

        private void TickCeilingHitImpact()
        {
            if (_ceilingHitControlTimer > 0f)
                _ceilingHitControlTimer = Mathf.Max(0f, _ceilingHitControlTimer - Time.deltaTime);

            if (_ceilingHitImpactTimer > 0f)
                _ceilingHitImpactTimer = Mathf.Max(0f, _ceilingHitImpactTimer - Time.deltaTime);
        }
    }
}