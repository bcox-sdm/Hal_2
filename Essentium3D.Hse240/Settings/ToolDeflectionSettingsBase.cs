using System;

using Essentium3D.Hse.Models;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse240.Settings
{
    // JJF -- There may be an opportunity to consolidate with ToolheadT0Settings if we keep this parameter. Added 10.10.22
    public abstract class ToolDeflectionSettingsBase<T> : HseSerializableSettings<T> where T : class, ISerializableSettings, new()
    {
        #region Members

        // This was manually found and accounts for the trigger deflection distance and an average bed squishiness. Should be found for different bed surfaces.
        private double _deflectionConstant = 0.06; // Units of mm

        #endregion Members

        #region Properties
        
        public abstract int ToolheadId { get; protected set; }
        public virtual double TargetTemperature { get; set; } = -1;
        public virtual double ActualTemperature { get; set; } = -1;
        public virtual double DeflectionConstant { get => GetDeflectionConstant(); set => SetDeflectionConstant(value); }

        #endregion Properties

        #region Methods
        
        private void SetDeflectionConstant(double value)
        {
            // If the deflection constant is greater than 1mm then there may be some other hardware issue. 
            if (value < -1 || value > 1)
            {
                throw new ArgumentOutOfRangeException($"Deflection constant out of bounds. Limits are [-1, 1]");
            }

            _deflectionConstant = value;
        }

        private double GetDeflectionConstant()
        {
            return _deflectionConstant;
        }
     
        #endregion Methods
    }
}
