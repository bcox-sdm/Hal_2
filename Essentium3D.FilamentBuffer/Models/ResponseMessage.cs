using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.FilamentBuffer.Enums;
using System.Diagnostics;

namespace Essentium3D.FilamentBuffer.Models
{
    public class ResponseMessage
    {
        public Response Response { get; set; }
        public int ModuleId { get; set; }
        public List<int> Parameters { get; set; } = new List<int>();


        /// <summary>
        /// Returns true if <paramref name="msg"/> is a valid Response Msg
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ResponseMessage ValidResponseMessage(string msg, Func<int,bool> validateModuleId)
        {

            // check for not emptu
            if (string.IsNullOrEmpty(msg))
            {
                Logger.WriteError("Empty Message Received: ");
                return null;
            }

            var messages = msg.Split(",");
            // Check minimum syntax Module_ID,Response
            if (messages.Count() < 2)
            {
                Logger.WriteError("Invalid Message Syntax on Response: " + msg);
                return null;
            }

            // Check Valid Module_ID Syntax
            if (!int.TryParse(messages[0], out int moduleId))
            {
                Logger.WriteError("Invalid ModuleID Syntax on Response: " + msg);
                return null;
            }

            // Check Valid Module_ID
            if (!validateModuleId(moduleId))
            {
                Logger.WriteError($"Invalid ModuleID on Response: " + msg);
                return null;
            }

            // Check valid response 
            if(!Enum.TryParse<Response>(messages[1], out Response response))
            {
                Logger.WriteError($"Invalid Response: " + msg);
                return null;
            }

            var responseMsg = new ResponseMessage()
            {
                ModuleId = moduleId,
                Response = response,
            };

            // validate number of parameters
            switch (response)
            {
                case Response.VERSION:
                    if (messages.Count() < 5)
                    {
                        Logger.WriteError($"Invalid number of Parameters on VERSION Response: " + msg);
                        return null;
                    }
                    break;
                case Response.TQP:
                    if (messages.Count() < 3)
                    {
                        Logger.WriteError($"Invalid number of Parameters on TQP Response: " + msg);
                        return null;
                    }
                    break;
                case Response.PRELOAD_SENSOR:
                    if (messages.Count() < 3)
                    {
                        Logger.WriteError($"Invalid number of Parameters on Preload Sensor Response: " + msg);
                        return null;
                    }
                    break;
                case Response.HEADSWITCH:
                    if (messages.Count() < 3)
                    {
                        Logger.WriteError($"Invalid number of Parameters on HeadSwitch Response: " + msg);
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
                    responseMsg.Parameters.Add(result);
                }
                else
                {
                    Logger.WriteError($"Invalid Parameter on Response: " + msg);
                    return null;
                }
            }

            return responseMsg;
        }





    }
}
