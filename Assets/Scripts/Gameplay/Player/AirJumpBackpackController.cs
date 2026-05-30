using DG.Tweening;
using UnityEngine;

namespace PlayerControl
{
    public class AirJumpBackpackController : MonoBehaviour
    {
        [SerializeField] private CharacterMovementController _movementController;
        [SerializeField] private Transform _thrusterFlame;
        [SerializeField] private Transform _animatedRoot;
        [SerializeField, Min(0.01f)] private float _animationDuration = 0.35f;
        [SerializeField, Min(1f)] private float _maxSquashScale = 1.25f;

        private Tween _animationTween;
        private Vector3 _initialScale;
        private Vector3 _initialThrusterFlameScale;

        private void Awake()
        {
            if (_animatedRoot != null)
                _initialScale = _animatedRoot.localScale;

            if (_thrusterFlame != null)
                _initialThrusterFlameScale = _thrusterFlame.localScale;

            SetThrustersActive(false);
        }

        private void OnEnable()
        {
            if (_movementController != null)
                _movementController.AirJumpPerformed += PlayAirJumpAnimation;
        }

        private void OnDisable()
        {
            if (_movementController != null)
                _movementController.AirJumpPerformed -= PlayAirJumpAnimation;

            _animationTween?.Kill();
            _animationTween = null;
            ResetScales();
            SetThrustersActive(false);
        }

        private void PlayAirJumpAnimation()
        {
            _animationTween?.Kill();

            ResetScales();
            SetThrustersActive(true);
            _animationTween = AnimateAirJump()
                .OnComplete(CompleteAirJumpAnimation);
        }

        private Tween AnimateAirJump()
        {
            Sequence sequence = DOTween.Sequence();
            if (_animatedRoot == null)
                return sequence
                    .AppendInterval(_animationDuration)
                    .Insert(0f, AnimateThrusterFlame());

            float halfDuration = _animationDuration * 0.5f;
            float squashY = _initialScale.y * (1f - (_maxSquashScale - 1f) * 0.35f);

            return sequence
                .Append(_animatedRoot.DOScaleX(_initialScale.x * _maxSquashScale, halfDuration).SetEase(Ease.OutQuad))
                .Join(_animatedRoot.DOScaleY(squashY, halfDuration).SetEase(Ease.OutQuad))
                .Join(_animatedRoot.DOScaleZ(_initialScale.z * _maxSquashScale, halfDuration).SetEase(Ease.OutQuad))
                .Append(_animatedRoot.DOScaleX(_initialScale.x, halfDuration).SetEase(Ease.OutBack))
                .Join(_animatedRoot.DOScaleY(_initialScale.y, halfDuration).SetEase(Ease.OutBounce))
                .Join(_animatedRoot.DOScaleZ(_initialScale.z, halfDuration).SetEase(Ease.OutBack))
                .Insert(0f, AnimateThrusterFlame());
        }

        private Tween AnimateThrusterFlame()
        {
            if (_thrusterFlame == null)
                return DOTween.Sequence().AppendInterval(_animationDuration);

            Vector3 punchScale = new Vector3(
                _initialThrusterFlameScale.x * 1.2f,
                _initialThrusterFlameScale.y * 4f,
                _initialThrusterFlameScale.z * 1.2f);

            return _thrusterFlame.DOPunchScale(punchScale, _animationDuration * 1.2f, 2, 1f);
        }

        private void CompleteAirJumpAnimation()
        {
            SetThrustersActive(false);
            _animationTween = null;
        }

        private void ResetScales()
        {
            if (_animatedRoot != null)
                _animatedRoot.localScale = _initialScale;

            if (_thrusterFlame != null)
                _thrusterFlame.localScale = _initialThrusterFlameScale;
        }

        private void SetThrustersActive(bool isActive)
        {
            if (_thrusterFlame != null)
                _thrusterFlame.gameObject.SetActive(isActive);
        }
    }
}
