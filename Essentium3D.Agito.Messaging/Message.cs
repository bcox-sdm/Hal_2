using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm.Services;
using AAComm.Shared;
namespace Essentium3D.Agito.Messaging
{
    public class Message
    {
        public string Body { get; set; }
        public Action<object, AACommEventArgs> Action { get; set; }
        public MessageType MessageType { get; set; }
        public bool ShowInConsole { get; set; }

        public Message()
        {
            MessageType = MessageType.Regular;
            ShowInConsole = true;
        }
    }
}
