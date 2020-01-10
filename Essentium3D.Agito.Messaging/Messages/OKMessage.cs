using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging.Messages.Abstract;
using Essentium3D.Agito.Messaging.Enum;
namespace Essentium3D.Agito.Messaging.Messages
{
    public sealed class OKMessage : Message
    {
        private const string defaultBody = DefaultResponseEnum.OK;

        public new MessageStatusType StatusType => MessageStatusType.OK;
        public OKMessage() : base(defaultBody)
        {
        }

        public OKMessage(string body = defaultBody): base(body)
        {
            
        }

        public OKMessage(string id = "", string body = defaultBody): base(id, body)
        {
           
        }
        
        public OKMessage(string id = "", string body = defaultBody, MessageTransportTypeEnum transportType = MessageTransportTypeEnum.Request): base(id, body, transportType)
        {
            
        }
    }
}
