using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging.Enum;
using Essentium3D.Agito.Messaging.Messages;
using Essentium3D.Agito.Messaging.Messages.Abstract;
namespace Essentium3D.Agito.Messaging
{
    public static class MessageFactory
    {
        public static Message CreateMessage(MessageStatusType messageStatusType)
        {
            switch (messageStatusType)
            {
                case MessageStatusType.OK:
                    return new OKMessage();
                case MessageStatusType.ERROR:
                    return new ErrorMessage();
                case MessageStatusType.INFORMATION:
                    return new InformationMessage();
            }

            return null;
        }
    }
}
