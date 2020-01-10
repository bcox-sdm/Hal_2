using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging.Interfaces;
using Essentium3D.Agito.Messaging.Enum;

namespace Essentium3D.Agito.Messaging.Messages.Abstract
{
    public abstract class Message : IMessage
    {
        public string Id { get; set; }
        public string Body { get; set; }
        public MessageStatusType StatusType { get; }
        public MessageTransportTypeEnum TransportType { get; set; }


        public Message(string body)
        {
            Body = body;
        }

        public Message(string id, string body)
        {
            Id = id;
            Body = body;
        }

        public Message(string id, string body, MessageTransportTypeEnum transportType = MessageTransportTypeEnum.Request)
        {
            Id = id;
            Body = body;
            TransportType = transportType;
        }

    }
}
