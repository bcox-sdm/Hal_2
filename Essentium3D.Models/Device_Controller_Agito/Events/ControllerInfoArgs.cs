using Common.GatedEvents;
using CommonNet6.Settings;
using Essentium3D.Agito.Core;

namespace Common.Events
{
    public class MessengerInfoArgs : BaseArgs, IDescribe
    {
        public string Name;
        public List<Messenger> Messengers;
        public CncSettingsCommon Settings;

        public MessengerInfoArgs(string Name, List<Messenger> Messengers, CncSettingsCommon Settings)
        {
            this.Name = Name;
            this.Messengers = Messengers;
            this.Settings = Settings;
        }

        public override string Describe(string Preface = "")
        {
            return Preface + "MessengerInfoArgs";
        }
    }
}
