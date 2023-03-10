namespace Essentium3D.FilamentBuffer.Enums
{
    public enum ReceivedMessages
    { 
        VERSION = 0,
        PRELOADED,
        LOAD,
        LOADDONE,
        HEADSWITCHPRESSED,
        UNLOADED,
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
          
        public Message(ClearCoreCommands command, uint cannisterNum) :this()
        {
            this.command = command;
            this.cannisterNum = cannisterNum;
            string message = command + cannisterNum.ToString();
        }
        
        public ClearCoreCommands command { get; set; }
        public uint cannisterNum { get; set; }
            
    }
}
