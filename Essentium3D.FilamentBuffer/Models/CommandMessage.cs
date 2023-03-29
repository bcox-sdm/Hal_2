using Essentium3D.FilamentBuffer.Enums;

namespace Essentium3D.FilamentBuffer.Models
{
    public class CommandMessage 
    {
        public Command Command { get; set; }
        public int ModuleId { get; set; }
        public List<int> Parameters { get; set; }

        /// <summary>
        /// Create message for commands with no parameters
        /// </summary>
        /// <param name="command"></param>
        /// <param name="moduleId"></param>
        public CommandMessage(Command command, int moduleId) 
        {
            Command = command;
            ModuleId = moduleId;
            Parameters = new List<int>();
        }

        /// <summary>
        /// Create message for commands with parameters
        /// </summary>
        /// <param name="command"></param>
        /// <param name="canister"></param>
        /// <param name="parameters"></param>
        public CommandMessage(Command command, int moduleId, List<int> parameters) : this(command, moduleId)
        {
            Parameters = parameters;
        }

        /// <summary>
        /// Message to be sent, Structure is:
        /// MODULE_ID,COMMAND[,PARAMETER_1][,PARAMETER_2][,PARAMETER_3] . . . [,PARAMETER_N]
        /// </summary>
        public string Message
        {
            get
            {
                string strParam = Parameters.Count() > 0 ? "," + string.Join(',', Parameters.ToArray()) : "";
                return $"{ModuleId},{Command.ToString()}{strParam}";
            }
        }

    }
}
