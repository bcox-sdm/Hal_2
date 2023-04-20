using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class LaserInfoArgs : BaseArgs, IDescribe
    {
        public int LaserID;         // which laser is targetted - zero based index
        public string ModelNumber;
        public string SerialNumber;
        public float MaxPower;

        /// <summary>
        /// Information about a laser
        /// </summary>
        /// <param name="LaserID"></param>
        /// <param name="MaxPower"></param>
        public LaserInfoArgs(int LaserID, string ModelNumber, string SerialNumber, float MaxPower)
        {
            this.LaserID = LaserID;
            this.ModelNumber = ModelNumber;
            this.SerialNumber = SerialNumber;
            this.MaxPower = MaxPower;
        }

        public string Describe(string Preface = "")
        {
            return Preface + " LaserID: " + LaserID + ", ModelNumber: " + ModelNumber + ", SerialNumber: " + SerialNumber + ", MaxPower: " + MaxPower;
        }
    }
}
