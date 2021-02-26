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
        GET_REGISTER = 1001,
        [Description("Keyword invalid to set parameter")]
        GET_CAN_CODE = 1002,
        [Description("Keyword invalid to send command")]
        SEND_COMMAND = 1003,
        [Description("Invalid operation while controller is disconnected")]
        NOT_CONNECTED = 1004,
        IS_BOOT_MODE = 1005,
        OUT_LIMITS = 1006,
        CONNECTION_ERROR = 1007,
        AXES_CONNECTION_ERROR = 1008,
        AXES_ERRORS = 1009,
        USER_PROGRAM_ERROR = 1010,
        SYNC_ILEGAL = 1011,
        ASYNC_ILEGAL = 1012,
        INVOLVED_AXIS_ERROR = 1013,
        KEYWORD_PARSE_ERROR = 1014,
        API_COMMS_ERROR = 1015,
        KEYWORD_OUT_LIMITS = 1016,
        KEYWORD_READ_ONLY = 1017,
        NO_PORTS_CONNECTED = 1018,
        GROUP_NOT_VALID = 1019,
        GROUP_ENTRY_NOT_VALID = 1020,
        UNKNOWN = 1021,
        LOGGER_ABOUT_PARSE_ERROR = 1022,
        SEND_SEGMENTS_ERROR = 1023,
        PUSH_SEGMENT_ERROR = 1024,
        SEND_SEGMENT_PART_ERROR = 1025,
        RETRY_ERROR = 1026,
        SEND_MESSAGE_ERROR = 1027,
    }
}
