using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public enum LaserControlType
    {
        ScannerControl = 0,
        OpenLoop = 1,
        ClosedLoop = 2,
        LaserManualControl = 3
    }

    public class LaserControlArgs : BaseArgs, IDescribe
    {
        /// <summary>
        ///  Note that closed loop control is defaulted at the device.  If this message is sent, it will override that setting
        /// </summary>
        private int Sequence;
        public int LaserId;                         // zero-based index of which laser is being used
        public LaserControlType Control;
        
        public float Kp;                            // PID control Proportional constant
        public float Ki;                            // PID control Integral constant
        public float Kd;                            // PID control Derivative constant
        public float Gpl;                           // Pyrometer to Laser Gain
        public bool ChangeCompleted;

        public int LayerNo { get { return 0; } }
        public int SequenceNo { get { return Sequence; } }
                                                    // Manual laser commands have a sequence number = -1, others are within a build file and have a sequential sequence number (Imagine that!)

        /// <summary>
        /// Information about a given layer
        /// </summary>
        /// <param name="Sequence"> Sequential number to process property changes and drawing commands, -1 if in manual mode </param>
        /// <param name="LaserId"> LaserID for parameters being sent</param>
        /// <param name="EnableClosedLoopControl">True to enable closed loop control</param>
        public LaserControlArgs(int Sequence, int LaserId, LaserControlType Control, bool ChangeCompleted = true, float Kp = 0, float Ki = 0, float Kd = 0, float Gpl = 0)
        {
            this.Sequence = Sequence;
            this.LaserId = LaserId;
            this.Control = Control;
            this.ChangeCompleted = ChangeCompleted;
            this.Kp = Kp;
            this.Ki = Ki;
            this.Kd = Kd;
            this.Gpl = Gpl;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "BuildData: Sequence=" + Sequence + ", LaserId = " + LaserId + ", Control =" + Control + 
                             ", Kp = " + Kp + ", Ki = " + Ki + ", Kd = " + Kd + ", Gpl = " + Gpl + ", ChangeCompleted =" + ChangeCompleted;
        }
    }
}
