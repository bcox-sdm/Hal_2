using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class JogArgs : BaseArgs, IDescribe
    {
        public bool StartJog;
        public bool JogPositive;

        public JogArgs(bool StartJog, bool JogPositive)
        {
            this.StartJog = StartJog;
            this.JogPositive = JogPositive;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "StartJog: " + StartJog + ", JogPositive: " + JogPositive;
        }
    }
}
