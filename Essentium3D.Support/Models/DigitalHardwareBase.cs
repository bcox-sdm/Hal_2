using Essentium3D.Support.Enumerations;
using Common.GatedEvents;
using CommonApp;

namespace Essentium3D.Support.Models
{
    public abstract class DigitalHardwareBase : IDescribe
    {
        protected GatedEventWithArgs<DigitalStateArgs> EventToSend;
        protected DigitalState LastValue = DigitalState.Unknown;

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

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        public string Describe(string Preface = "")
        {
            return EventToSend.Name;
        }

        #endregion IDescribe
    }
}


