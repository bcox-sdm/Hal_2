namespace Common
{
    public class DigitalInputSetting
    {
        public string MonitorName;
        public string Name;                                         // Input Name must match name of event sent to indicate status
        public string Port;
        public int Input;                                           // Input number, one's based

        public DigitalInputSetting(string monitorName, string name, string port, int input)
        {
            MonitorName = monitorName;
            Name = name;
            Port = port;
            Input = input;
        }
    }
}
