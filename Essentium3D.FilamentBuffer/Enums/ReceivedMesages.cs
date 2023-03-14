namespace Essentium3D.FilamentBuffer.Enums
{
    public enum ReceivedMessages
    { 
        VERSION = 0,
        TQP,
        PRELOADED,
        LOADED,
        HEADSWITCHPRESSED,
        UNLOADED,
        READYTOPRINT,
        RUNOUT,
        HEARTBEAT
    }
    public enum SmartFeederCommands
    {
        GETVERSION = 0,
        GETPRELOADEDSTATE = 1,
        PRELOAD,
        LOAD,
        LOADDONE,
        MOVE,
        STOP,
        UNLOAD,
        RUNOUT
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
