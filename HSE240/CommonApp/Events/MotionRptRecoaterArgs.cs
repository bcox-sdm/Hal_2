namespace CommonApp
{
    public class MotionRptRecoaterArgs : MotionRptArgs
    {
        public bool IsAtLeft;

        public MotionRptRecoaterArgs(double Position, bool IsMoving, bool IsFaulted, bool IsAtLeft) : base(Position, IsMoving, IsFaulted)
        {
            this.IsAtLeft = IsAtLeft;
        }

        public override string Describe(string Preface = "") { return base.Describe(Preface) + ", IsAtLeft:" + IsAtLeft; }
    }
}
