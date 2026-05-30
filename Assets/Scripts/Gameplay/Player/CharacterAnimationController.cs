using System.Collections.Generic;
using UnityEngine;

namespace PlayerControl
{
    public class CharacterAnimationController : MonoBehaviour
    {
        [SerializeField] private Animator _animator;

        [Header("Ceiling Hit Impact")]
        [SerializeField, Range(-1f, 1f)] private float _ceilingImpactHeadLookY = -1f;
        [SerializeField, Range(-1f, 1f)] private float _ceilingImpactBodyLookY = -0.85f;
        [SerializeField, Range(-1f, 1f)] private float _ceilingImpactLean = -0.35f;

        private readonly int _moveSpeedHash = Animator.StringToHash("MoveSpeed");
        private readonly int _isJumpingAnimHash = Animator.StringToHash("IsJumping");
        private readonly int _isGroundedHash = Animator.StringToHash("IsGrounded");
        private readonly int _currentGaitHash = Animator.StringToHash("CurrentGait");
        private readonly int _strafeDirectionXHash = Animator.StringToHash("StrafeDirectionX");
        private readonly int _strafeDirectionZHash = Animator.StringToHash("StrafeDirectionZ");
        private readonly int _isStrafingHash = Animator.StringToHash("IsStrafing");
        private readonly int _isWalkingHash = Animator.StringToHash("IsWalking");
        private readonly int _isStoppedHash = Animator.StringToHash("IsStopped");
        private readonly int _movementInputHeldHash = Animator.StringToHash("MovementInputHeld");
        private readonly int _ceilingImpactWeightHash = Animator.StringToHash("CeilingImpactWeight");
        private readonly int _isCeilingImpactingHash = Animator.StringToHash("IsCeilingImpacting");
        private readonly int _ceilingImpactHash = Animator.StringToHash("CeilingImpact");
        private readonly int _headLookYHash = Animator.StringToHash("HeadLookY");
        private readonly int _bodyLookYHash = Animator.StringToHash("BodyLookY");
        private readonly int _leanValueHash = Animator.StringToHash("LeanValue");

        private HashSet<int> _animatorParameterHashes;

        private void Awake()
        {
            CacheAnimatorParameters();
        }

        public void SetJumpingAnimation(bool isJumping)
        {
            _animator.SetBool(_isJumpingAnimHash, isJumping);
        }

        public void PlayCeilingImpact(float impactWeight)
        {
            if (!HasParameter(_ceilingImpactHash))
                return;

            if (HasParameter(_ceilingImpactWeightHash))
                _animator.SetFloat(_ceilingImpactWeightHash, impactWeight);

            _animator.SetTrigger(_ceilingImpactHash);
        }

        public void UpdateAnimator(CharacterAnimationState state)
        {
            _animator.SetFloat(_moveSpeedHash, state.MoveSpeed);
            _animator.SetInteger(_currentGaitHash, (int)state.CurrentGait);
            _animator.SetBool(_isGroundedHash, state.IsGrounded);
            _animator.SetFloat(_strafeDirectionXHash, state.StrafeDirectionX);
            _animator.SetFloat(_strafeDirectionZHash, state.StrafeDirectionZ);
            _animator.SetFloat(_isStrafingHash, state.IsStrafing);
            _animator.SetBool(_isWalkingHash, state.IsWalking);
            _animator.SetBool(_isStoppedHash, state.IsStopped);
            _animator.SetBool(_movementInputHeldHash, state.MovementInputHeld);

            if (HasParameter(_ceilingImpactWeightHash))
                _animator.SetFloat(_ceilingImpactWeightHash, state.CeilingImpactWeight);

            if (HasParameter(_isCeilingImpactingHash))
                _animator.SetBool(_isCeilingImpactingHash, state.IsCeilingImpacting);

            ApplyCeilingImpactPose(state.CeilingImpactWeight);
        }

        private void ApplyCeilingImpactPose(float impactWeight)
        {
            float clampedImpactWeight = Mathf.Clamp01(impactWeight);

            if (HasParameter(_headLookYHash))
                _animator.SetFloat(_headLookYHash, _ceilingImpactHeadLookY * clampedImpactWeight);

            if (HasParameter(_bodyLookYHash))
                _animator.SetFloat(_bodyLookYHash, _ceilingImpactBodyLookY * clampedImpactWeight);

            if (HasParameter(_leanValueHash))
                _animator.SetFloat(_leanValueHash, _ceilingImpactLean * clampedImpactWeight);
        }

        private bool HasParameter(int parameterHash)
        {
            if (_animator == null)
                return false;

            if (_animatorParameterHashes == null)
                CacheAnimatorParameters();

            return _animatorParameterHashes.Contains(parameterHash);
        }

        private void CacheAnimatorParameters()
        {
            _animatorParameterHashes = new HashSet<int>();

            if (_animator == null)
                return;

            foreach (AnimatorControllerParameter parameter in _animator.parameters)
            {
                _animatorParameterHashes.Add(parameter.nameHash);
            }
        }
    }
}
