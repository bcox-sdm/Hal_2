using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging.Interfaces;
using Essentium3D.Agito.Messaging.Messages.Abstract;
using Essentium3D.Agito.Messaging.Messages;
namespace Essentium3D.Agito.Messaging
{
    public class MessagePublisher : IMessagePublisher
    {
        private List<IMessageConsumer> consumers = new List<IMessageConsumer>();

        public MessagePublisher()
        {
            
        }

        public void SubscribeConsumer(IMessageConsumer consumer)
        {
            consumers.Add(consumer);
        }

        public void UnsubscribeConsumer(IMessageConsumer consumer)
        {
            consumers.Remove(consumer);
        }

        public void SendMessageToConsumers(Message message)
        {

            // call this method in order to notify the subscribers a new message has been published
            foreach(var consumer in consumers)
            {
                consumer.ConsumePublishedMessage(message);
            }
        }
    }
}
