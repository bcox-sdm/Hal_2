using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging.Messages.Abstract;
namespace Essentium3D.Agito.Messaging.Interfaces
{
    public interface IMessagePublisher
    {
        void SubscribeConsumer(IMessageConsumer sender);
        void UnsubscribeConsumer(IMessageConsumer sender);
        void SendMessageToConsumers(Message message);
    }
}
