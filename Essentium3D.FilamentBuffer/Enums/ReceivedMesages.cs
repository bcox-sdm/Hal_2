namespace Essentium3D.FilamentBuffer.Enums
{
    public enum ReceivedMessages
    { 
        VERSION = 0,
        TQP,
        PRELOADED,
        LOAD_DONE,
        HEADSWITCH_PRESSED,
        UNLOADED,
        RUNOUT,
        HEART_BEAT
    }
    public enum SmartFeederCommands
    {
        GETVERSION = 0,
        LOAD = 1,
        STOP_LOAD = 2,
        START_AUTO_MODE = 3,
        STOP_AUTO_MODE = 4,
        UNLOAD = 5
    }

    public struct Message
    {
          
        public Message(SmartFeederCommands command, int canister) :this()
        {
            this.command = command;
            this.canisterNum = canister;
            string message = command + canister.ToString();
        }
        
        public SmartFeederCommands command { get; set; }
        public int canisterNum { get; set; }
            
    }
}
