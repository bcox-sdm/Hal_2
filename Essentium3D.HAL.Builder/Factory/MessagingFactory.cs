using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging;
namespace Essentium3D.HAL.Builder.Factory
{
    public class MessagingFactory
    {

        #region Singleton
        private static MessagingFactory instance = null;
        private static object padlock = new object();
        MessagingFactory()
        {

        }

        public static MessagingFactory Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new MessagingFactory();
                    }
                }
                return instance;
            }
        }
        #endregion
        public Messenger Create(string propertiesConfigurationFile)
        {
            return new Messenger(propertiesConfigurationFile);
        }
    }
}
