using System;

using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    [Flags]
    public enum EStops
    {
        None = 0,
        UpperChamber = 1, 
        Laser1 = 2, 
        Laser2 = 4, 
        Optical = 8
    };

    public class EStopArgs : BaseArgs, IDescribe
    {
        public EStops EStopsPressed;

        /// <summary>
        /// Describes which estop(s) have been pressed
        /// </summary>
        /// <param name="EStopsPressed"></param>
        public EStopArgs(EStops EStopsPressed)
        {
            this.EStopsPressed = EStopsPressed;
        }

        public string Describe(string Preface = "") { return Preface + " EStops Pressed: " + EStopsPressed; }
    }
}
