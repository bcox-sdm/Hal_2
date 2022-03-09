using System.Collections.Generic;
using Essentium3D.Support.Models;

namespace Essentium3D.Support.Settings
{
    public class DigitalOutputProfileSettings : SerializableSettingsBase
    {
        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Application:
         *		[None]
         *		
         *	Developer:
         *		[None]
         *		
         */
        #endregion Description

        #region Properties

        public Dictionary<int, Cycle> TimingProfilesMs { get; set; } = new Dictionary<int, Cycle>()
        {
            [0] = new Cycle(new PeriodHigh(0), new PeriodLow(0), int.MaxValue),
        };

        #endregion Properties
    }
}
