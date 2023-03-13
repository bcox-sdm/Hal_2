namespace Essentium3D.FilamentBuffer.Enums
{
    public enum ReceivedMessages
    { 
        VERSION = 0,
        TQP,
        PRELOADED,
        LOAD,
        LOADDONE,
        HEADSWITCHPRESSED,
        UNLOADED,
        READYTOPRINT,
        RUNOUT
    
    }
    public enum ClearCoreCommands
    {
        GETVERSION = 0,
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
          
        public Message(ClearCoreCommands command, int canister) :this()
        {
            this.command = command;
            this.canisterNum = canister;
            string message = command + canister.ToString();
        }
        
        public ClearCoreCommands command { get; set; }
        public int canisterNum { get; set; }
            
    }
}
