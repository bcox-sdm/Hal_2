using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class MotionDoneArgs : BaseArgs, IDescribe
    {
        public enum eMotionType { StallRecovery }

        public eMotionType MotionType;
        public MotorAxis MotorAxis;                        // Motor to Move

        public MotionDoneArgs(MotorAxis MotorAxis, eMotionType MotionType)
        {
            this.MotorAxis = MotorAxis;
            this.MotionType = MotionType;
        }

        public string Describe(string Preface = "") { return Preface + " Motor: " + MotorAxis + ", MotionType: "+MotionType;}
    }
}
