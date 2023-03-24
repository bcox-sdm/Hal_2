using Essentium3D.FilamentBuffer.Enums;

namespace Essentium3D.FilamentBuffer.Models
{
    public struct CommandMessage
    {
        /// <summary>
        /// Create message for commands with no parameters
        /// </summary>
        /// <param name="command"></param>
        /// <param name="canister"></param>
        public CommandMessage(Commands command, int canister) 
        {
            Command = command;
            CanisterNum = canister;
            Parameters = new List<int>();
        }

        /// <summary>
        /// Create message for commands with parameters
        /// </summary>
        /// <param name="command"></param>
        /// <param name="canister"></param>
        /// <param name="parameters"></param>
        public CommandMessage(Commands command, int canister, List<int> parameters) : this(command, canister)
        {
            Parameters = parameters;
        }

        public Commands Command { get; set; }
        public int CanisterNum { get; set; }
        public List<int> Parameters { get; set; }
        public string Message
        {
            get
            {
                string strParam = Parameters.Count() > 0 ? "," + string.Join(',', Parameters.ToArray()) : "";
                return $"{CanisterNum},{(int)Command}{strParam}";
            }
        }

    }
}
