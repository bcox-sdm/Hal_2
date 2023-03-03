using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public enum MotorAxis { PartsPiston, Right, LeftFront, LeftRear, Recoater, LeftFeed, RightFeed };

    public class PowerLevelArgs : BaseArgs, IDescribe
    {
        public int PowerLevel;                                      // Percent power to use for move
        public MotorAxis MotorToSet;                        // Motor to Move

        public PowerLevelArgs(int PowerLevel, MotorAxis motorToSet)
        {
            this.PowerLevel = PowerLevel;
            this.MotorToSet = motorToSet;
        }

        public string Describe(string Preface = "") { return Preface + " Power Level: " + PowerLevel + ", Motor: " + MotorToSet;}
    }
}
