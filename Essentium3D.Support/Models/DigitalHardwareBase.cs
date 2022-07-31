using Essentium3D.Support.Enumerations;

namespace Essentium3D.Support.Models
{
    public abstract class DigitalHardwareBase
    {
        public static bool ToLogicalState(DigitalState state)
        {
            ValidOrThrow(state);

            return state == DigitalState.High ? true : false;
        }

        public static DigitalState FromLogicalState(bool state)
        {
            return state ? DigitalState.High : DigitalState.Low;
        }

        protected static void ValidOrThrow(DigitalState state)
        {
            if (state == DigitalState.Unknown)
            {
                throw new System.Exception($"Encountered unknown state.");
            }
        }
    }
}


