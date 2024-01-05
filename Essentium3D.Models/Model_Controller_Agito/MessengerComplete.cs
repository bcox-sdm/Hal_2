using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;

using Newtonsoft.Json;

using System.IO;

namespace Model_Controller_Agito
{

    public class MessengerComplete : Messenger
    {
        public string Name;
        private MessengerComplete(string Name, MessagingConfiguration messagingConfiguration) : base(messagingConfiguration)
        {
            this.Name = Name;
        }

        public static MessengerComplete Create(string Name, MessagingConfiguration messagingConfiguration)
        {
            return new MessengerComplete(Name, messagingConfiguration);
        }
    }
}
