using Common;
using CommonNet6.Settings;
using Device_Controller_Agito.Models;
using Essentium3D.Agito.Domain.Configuration;

namespace Model_Controller_Agito.Settings
{
    public class ControllerSettings
    {
        public string Name { get; set; }
        public string StatusMonitorName { get; set; } = "Status";   // Set to "None" or "" if no status reporting wanted for this controller
        public ControllerConfiguration controllerSettings { get; set; } = new ControllerConfiguration();
        public CncSettingsCommon CncSettings { get; set; } = new CncSettingsCommon();
        public MessagingConfiguration messengerSettings { get; set; } = new MessagingConfiguration();
        public bool EnableVersionCheck { get; set; } = true;
        public List<MonitorSettings> MonitorsSettings { get; set; } = new List<MonitorSettings>();
        public bool DisableBulkSegments { get; set; } = false;
        public List<DigitalInputSetting> DigitalInputSettings { get; set; } = new List<DigitalInputSetting>();
        public List<DigitalOutputSetting> DigitalOutputSettings { get; set; } = new List<DigitalOutputSetting>();
        public List<DataLoggerEntry> DataLoggerEntries { get; set; } = new List<DataLoggerEntry>();
        public virtual double TimeOut_ResetPrograms { get; set; } = 8000;
    }
}
