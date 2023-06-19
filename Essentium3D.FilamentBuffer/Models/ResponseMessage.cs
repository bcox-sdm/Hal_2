using Essentium3D.SmartFeeder.Enums;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using smartFeeder = Essentium3D.SmartFeeder.Models.ClearCoreSmartFeeder;

namespace Essentium3D.SmartFeeder.Models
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
        public static ResponseMessage ValidResponseMessage(string msg, Func<int, bool> validateModuleId)
        {

            // check for not emptu
            if (string.IsNullOrEmpty(msg))
            {
                smartFeeder.Log.LogError("Empty Message Received: ");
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
            if (!Enum.TryParse(messages[1], out Response response))
            {
                smartFeeder.Log?.LogError($"Invalid Response: " + msg);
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
                        smartFeeder.Log?.LogError($"Invalid number of Parameters on VERSION Response: " + msg);
                        return null;
                    }
                    break;
                case Response.TORQUE:
                    if (messages.Count() < 3)
                    {
                        smartFeeder.Log?.LogError($"Invalid number of Parameters on TQP Response: " + msg);
                        return null;
                    }
                    break;
                case Response.PRELOAD_SENSOR:
                    if (messages.Count() < 3)
                    {
                        smartFeeder.Log?.LogError($"Invalid number of Parameters on Preload Sensor Response: " + msg);
                        return null;
                    }
                    break;
                case Response.HEADSWITCH:
                    if (messages.Count() < 3)
                    {
                        smartFeeder.Log?.LogError($"Invalid number of Parameters on HeadSwitch Response: " + msg);
                        return null;
                    }
                    break;
                case Response.STATUS:
                    //TODO Add MotorStatus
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
                    smartFeeder.Log?.LogError($"Invalid Parameter on Response: " + msg);
                    return null;
                }
            }

            return responseMsg;
        }

        /// <summary>
        /// Message to be sent, Structure is:
        /// MODULE_ID,RESPONSE[,PARAMETER_1][,PARAMETER_2][,PARAMETER_3] . . . [,PARAMETER_N]
        /// </summary>
        public string Message
        {
            get
            {
                string strParam = Parameters.Count() > 0 ? "," + string.Join(',', Parameters.ToArray()) : "";
                return $"{ModuleId},{Response.ToString()}{strParam}&";
            }
        }


    }
}
