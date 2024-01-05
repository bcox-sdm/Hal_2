using Essentium3D.Agito.Domain.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model_Controller_Agito.Settings
{
    public class ControllerSettings
    {
        public string Name { get; set; } = "Controller101";
        public ControllerConfiguration controllerSettings { get; set; } = new ControllerConfiguration();
        public MessagingConfiguration messengerSettings { get; set; } = new MessagingConfiguration();
        public bool EnableVersionCheck { get; set; } = true;
    }
}
