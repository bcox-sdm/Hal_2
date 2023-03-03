using Common.GatedEvents;

namespace Common.Events
{
    public enum MachineStates { Normal, Warning, Fault, Shutdown }

    public delegate void ErrorEventHandler(ErrorEventArgs e);

    public class ErrorEventArgs : BaseArgs, IDescribe
    {
        public MachineStates State { get; set; }
        public string Model { get; set; }
        public string Device { get; set; }
        public uint Code { get; set; }
        public string Description { get; set; }

        public ErrorEventArgs(MachineStates State, string Model, uint Code, string Description) : this(State, Model, "", Code, Description)
        {
        }

        public ErrorEventArgs(MachineStates State, string Model, string Device, uint Code, string Description)
        {
            this.State = State;
            this.Model = Model;
            this.Device = Device;
            this.Code = Code;
            this.Description = Description;
        }

        public string Describe(string Preface="")
        {
            return Preface + "ErrorEvent: State="+State+", location: "+Model+"-"+Device+", Desc: "+Code+"-"+Description;
        }
    }
}
