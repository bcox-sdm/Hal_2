using Common.Config;

namespace Model_Controller_Agito.Settings
{
    internal class ControllerAgitoSettings : HseSerializableSettings<ControllerAgitoSettings>
    {
        public List<ControllerSettings> controllerListSettings { get; set; } = new List<ControllerSettings>() { new ControllerSettings() };
        public int TimeOut_ResetPrograms { get; set; } = 8000;      // Note that this time applies to resetting user programs in all controllers
    }
}
