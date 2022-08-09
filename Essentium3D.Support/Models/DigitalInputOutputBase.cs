using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public abstract class DigitalInputOutputBase : DigitalHardwareBase, IDigitalInputOutput
    {
        #region Properties

        public DigitalState State { get => GetState(); set => SetStateInternal(value); }

        #endregion Properties

        #region Constructor

        public DigitalInputOutputBase()
        {

        }

        #endregion Constructor

        #region Methods

        public abstract void SetState(DigitalState state);

        public abstract DigitalState GetState();

        private void SetStateInternal(DigitalState state)
        {
            ValidOrThrow(state);
            SetState(state);
        }

        #endregion Methods
    }
}


