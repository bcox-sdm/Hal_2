using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public enum PartsPistonMotor { LeftFront, LeftRear, Right, All };

    public class SpecMoveArgs : BaseArgs, IDescribe
    {
        public double Displacement;                                 // Relative displacement for move, mm
        public PartsPistonMotor MotorToMove;                        // Motor to Move
        public bool DetectStall;                                    // True if not to error out on stall

        public SpecMoveArgs(double Displacement, PartsPistonMotor MotorToMove, bool DetectStall)
        {
            this.Displacement = Displacement;
            this.MotorToMove = MotorToMove;
            this.DetectStall = DetectStall;
        }

        public string Describe(string Preface = "") { return Preface + " Displacement: " + Displacement + ", Motor: " + MotorToMove + ", DetectStall: " + DetectStall; }
    }
}
