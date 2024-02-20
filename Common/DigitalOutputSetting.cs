namespace Common
{
    public class DigitalOutputSetting : DigitalInputSetting
    {
        public string Register;
        public DigitalOutputSetting(string monitorName, string name, string port, int input,  string register) : base(monitorName, name, port, input)
        {
            Register = register;
        }
    }
}
