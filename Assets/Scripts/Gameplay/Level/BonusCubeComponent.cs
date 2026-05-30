using DamageNumbersPro;
using DG.Tweening;
using UnityEngine;

namespace LevelComponents
{
    public class BonusCubeComponent : MonoBehaviour
    {
        [SerializeField]
        private DamageNumber bonusNumberPrefab;

        [SerializeField]
        private string bonusText = "+1";

        [SerializeField] private Vector3 popupOffset = Vector3.up * 0.5f;

        [SerializeField]
        private float hitCooldown = 0.15f;

        [Header("Hit Animation")]
        [SerializeField] private float hitAnimationOutDuration = 0.1f;
        [SerializeField] private float hitAnimationReturnDuration = 0.18f;
        [SerializeField] private float hitAnimationXScaleMultiplier = 1.15f;
        [SerializeField] private float hitAnimationYScaleMultiplier = 0.85f;
        [SerializeField] private float hitAnimationMoveUpDistance = 0.12f;
        [SerializeField] private float hitAnimationMoveDelay = 0.1f;

        private float nextHitTime;
        private Vector3 initialLocalPosition;
        private Vector3 initialLocalScale;
        private Sequence hitAnimationSequence;

        public void HitFromBelow()
        {
            if (Time.time < nextHitTime)
                return;

            nextHitTime = Time.time + hitCooldown;
            PlayHitAnimation();

            if (bonusNumberPrefab == null)
                return;

            bonusNumberPrefab.Spawn(transform.position + popupOffset, bonusText);
        }

        private void Awake()
        {
            initialLocalPosition = transform.localPosition;
            initialLocalScale = transform.localScale;

            if (bonusNumberPrefab != null)
                bonusNumberPrefab.Spawn(transform.position, string.Empty); // preloading
        }

        private void OnDisable()
        {
            hitAnimationSequence?.Kill();

            transform.localPosition = initialLocalPosition;
            transform.localScale = initialLocalScale;
        }

        private void PlayHitAnimation()
        {
            hitAnimationSequence?.Kill();

            Vector3 hitScale = new Vector3(
                initialLocalScale.x * hitAnimationXScaleMultiplier,
                initialLocalScale.y * hitAnimationYScaleMultiplier,
                initialLocalScale.z);
            const float reboundStrength = 0.35f;
            Vector3 reboundScale = initialLocalScale - (hitScale - initialLocalScale) * reboundStrength;
            Vector3 hitPosition = initialLocalPosition + Vector3.up * hitAnimationMoveUpDistance;
            
            hitAnimationSequence = DOTween.Sequence()
                .Append(transform.DOScale(hitScale, hitAnimationOutDuration).SetEase(Ease.OutQuad))
                .Insert(hitAnimationMoveDelay, transform.DOLocalMove(hitPosition, hitAnimationOutDuration).SetEase(Ease.OutQuad))
                .Append(transform.DOScale(reboundScale, hitAnimationReturnDuration * 0.55f).SetEase(Ease.OutQuad))
                .Join(transform.DOLocalMove(initialLocalPosition, hitAnimationReturnDuration).SetEase(Ease.InOutQuad))
                .Append(transform.DOScale(initialLocalScale, hitAnimationReturnDuration).SetEase(Ease.InOutQuad));
        }
    }
}
