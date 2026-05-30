namespace PlayerControl
{
    public struct CharacterAnimationState
    {
        public float MoveSpeed;
        public CharacterGait CurrentGait;
        public bool IsGrounded;
        public float StrafeDirectionX;
        public float StrafeDirectionZ;
        public float IsStrafing;
        public bool IsWalking;
        public bool IsStopped;
        public bool MovementInputHeld;
        public float CeilingImpactWeight;
        public bool IsCeilingImpacting;
    }
}
