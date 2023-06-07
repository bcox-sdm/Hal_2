using Essentium3D.SmartFeeder.Enums;
using Microsoft.Extensions.Logging;
using smartFeeder = Essentium3D.SmartFeeder.Models.ClearCoreSmartFeeder;
namespace Essentium3D.SmartFeeder.Models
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
                return $"{ModuleId},{Command.ToString()}{strParam}\n";
            }
        }


        /// <summary>
        /// Returns true if <paramref name="msg"/> is a valid Response Msg
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static CommandMessage ValidCommandMessage(string msg, Func<int, bool> validateModuleId)
        {

            // check for not emptu
            if (string.IsNullOrEmpty(msg))
            {
                smartFeeder.Log?.LogError("Empty Message Received: ");
                return null;
            }

            var messages = msg.Split(",");
            // Check minimum syntax Module_ID,Response
            if (messages.Count() < 2)
            {
                smartFeeder.Log?.LogError("Invalid Message Syntax on Response: " + msg);
                return null;
            }

            // Check Valid Module_ID Syntax
            if (!int.TryParse(messages[0], out int moduleId))
            {
                smartFeeder.Log?.LogError("Invalid ModuleID Syntax on Response: " + msg);
                return null;
            }

            // Check Valid Module_ID
            if (!validateModuleId(moduleId))
            {
                smartFeeder.Log?.LogError($"Invalid ModuleID on Response: " + msg);
                return null;
            }

            // Check valid response 
            if (!Enum.TryParse(messages[1], out Command command))
            {
                smartFeeder.Log?.LogError($"Invalid Response: " + msg);
                return null;
            }

            var commandMsg = new CommandMessage(command, moduleId);

            switch (command)
            {
                case Command.MOVE_STEPS:
                    if (messages.Count() < 4)
                    {
                        smartFeeder.Log?.LogError($"Invalid number of Parameters on {command.ToString()} Command: " + msg);
                        return null;
                    }
                    break;
                case Command.JOG_UP:
                case Command.JOG_DOWN:
                case Command.LOAD:
                case Command.UNLOAD:
                    if (messages.Count() < 3)
                    {
                        smartFeeder.Log?.LogError($"Invalid number of Parameters on {command.ToString()} Command: " + msg);
                        return null;
                    }
                    break;
                default:
                    break;  
            }

            // Get Parameters
            for (int i = 2; i < messages.Count(); i++)
            {
                if (int.TryParse(messages[i], out int result))
                {
                    commandMsg.Parameters.Add(result);
                }
                else
                {
                    smartFeeder.Log?.LogError($"Invalid Parameter on Response: " + msg);
                    return null;
                }
            }

            return commandMsg;
        }

    }
}
