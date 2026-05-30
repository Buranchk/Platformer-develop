using PlayerControl;
using Synty.AnimationBaseLocomotion.Samples.InputSystem;
using UnityEngine;

public class SimpleCharacterController : MonoBehaviour, IPlayerObject
{
    [Header("Controllers")]
    [SerializeField]
    private InputReader _inputReader;
    [SerializeField]
    private CharacterMovementController _movementController;
    [SerializeField]
    private CharacterAnimationController _animationController;

    private void Update()
    {
        _movementController.CalculateMoveDirection(_inputReader._moveComposite.x);
        _movementController.CheckIfStopped();
        _movementController.FaceMoveDirection();

        if (_movementController.ApplyGravity())
        {
            _animationController.SetJumpingAnimation(false);
        }

        _movementController.Move();
        _animationController.UpdateAnimator(_movementController.AnimationState);
    }

    private void OnEnable()
    {
        _inputReader.onJumpPerformed += OnJump;
        _movementController.CeilingHitImpactPerformed += OnCeilingHitImpact;
    }

    private void OnDisable()
    {
        _inputReader.onJumpPerformed -= OnJump;
        _movementController.CeilingHitImpactPerformed -= OnCeilingHitImpact;
    }

    private void OnJump()
    {
        if (_movementController.TryJump())
        {
            _animationController.SetJumpingAnimation(true);
        }
    }

    private void OnCeilingHitImpact(float impactWeight)
    {
        _animationController.SetJumpingAnimation(false);
        _animationController.PlayCeilingImpact(impactWeight);
    }
    
    public void KillZoneEntered()
    {
        _movementController.Respawn();
    }
}
