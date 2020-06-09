using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm.Services;
using AAComm.Shared;
namespace Essentium3D.Agito.Core
{
    /// <summary>
    /// Class <c>AgitoMessage</c> contains all the information needed to send a message to the controller
    /// </summary>
    public class Message
    {
        /// <summary>
        /// Message Body contains the format on which Agito CAN commands are defined. Example: "AMotorOn = 1"
        /// </summary>
        public string Body { get; set; }
        
        /// <summary>
        /// Callback handle to the controller reply to the message
        /// </summary>
        public Action<object, AACommEventArgs> Action { get; set; }

        /// <summary>
        /// Message type as defined by Agito AAComm.Shared
        /// </summary>
        public MessageType MessageType { get; set; } 

        /// <summary>
        /// Initialize Message with Regular type
        /// </summary>
        public Message()
        {
            MessageType = MessageType.Regular;
        }
    }
}
