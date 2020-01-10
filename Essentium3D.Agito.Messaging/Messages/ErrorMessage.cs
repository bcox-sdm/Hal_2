using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging.Messages.Abstract;
using Essentium3D.Agito.Messaging.Enum;
namespace Essentium3D.Agito.Messaging.Messages
{
    public sealed class ErrorMessage : Message
    {
        private const string defaultBody = DefaultResponseEnum.ERROR;

        public new MessageStatusType StatusType => MessageStatusType.ERROR;
        public ErrorMessage() : base(defaultBody)
        {
        }

        public ErrorMessage(string body = defaultBody) : base(body)
        {

        }

        public ErrorMessage(string id = "", string body = defaultBody) : base(id, body)
        {

        }

        public ErrorMessage(string id = "", string body = defaultBody, MessageTransportTypeEnum transportType = MessageTransportTypeEnum.Request) : base(id, body, transportType)
        {

        }
    }
}
