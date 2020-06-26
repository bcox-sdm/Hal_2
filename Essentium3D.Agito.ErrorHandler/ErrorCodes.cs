using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.ErrorHandler
{
    public enum AgitoWrapperErrorCodes
    {
        //Messenger
        [Description("Not possible to send message to controller")]
        MESSAGE_ERROR = 1000,
        [Description("Value or keyword invalid to set parameter")]
        SET_REGISTER = 1001,
        [Description("Keyword invalid to set parameter")]
        GET_PARAMETER = 1002,
        [Description("Keyword invalid to send command")]
        SEND_COMMAND = 1003,
        [Description("Invalid operation while controller is disconnected")]
        NOT_CONNECTED = 1004,
        IS_BOOT_MODE = 1005,
        OUT_LIMITS = 1006,
        CONNECTION_ERROR = 1007,
        AXES_CONNECTION_ERROR = 1008,
        AXES_ERRORS = 1009,
    }
}
