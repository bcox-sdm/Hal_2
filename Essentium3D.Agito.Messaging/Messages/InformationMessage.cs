using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging.Messages.Abstract;
using Essentium3D.Agito.Messaging.Enum;
namespace Essentium3D.Agito.Messaging.Messages
{
    public sealed class InformationMessage : Message
    {
        private const string defaultBody = DefaultResponseEnum.INFORMATION;

        public new MessageStatusType StatusType => MessageStatusType.INFORMATION;
        public InformationMessage() : base(defaultBody)
        {
        }

        public InformationMessage(string body = defaultBody) : base(body)
        {

        }

        public InformationMessage(string id = "", string body = defaultBody) : base(id, body)
        {

        }

        public InformationMessage(string id = "", string body = defaultBody, MessageTransportTypeEnum transportType = MessageTransportTypeEnum.Request) : base(id, body, transportType)
        {

        }
    }
}
