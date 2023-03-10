namespace Essentium3D.FilamentBuffer.Enums
{
    public enum ReceivedMessages
    { 
        VERSION = 0,
        PRELOAD,
        LOAD,
        LOADDONE,
        PRINT,
        RUNOUT
    
    }
    public enum ClearCoreCommands
    {
        VERSION = 0,
        PRELOAD,
        LOAD,
        LOADDONE,
        PRINT,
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
