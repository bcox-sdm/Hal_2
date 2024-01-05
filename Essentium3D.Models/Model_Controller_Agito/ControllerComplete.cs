using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Model_Controller_Agito.Settings;

namespace Model_Controller_Agito
{
    public class ControllerComplete : Controller
    {
        public string Name;
        public ControllerSettings Settings;

        public ControllerComplete(Messenger messenger ) : base( messenger ) 
        { 
        }

        public static ControllerComplete Create(ControllerSettings controllerSettings, Messenger messenger)
        {
            return new ControllerComplete(messenger)
            {
                Name = controllerSettings.Name,
                Settings = controllerSettings,
                InitialConfiguration = controllerSettings.controllerSettings
            };
        }
    }
}
