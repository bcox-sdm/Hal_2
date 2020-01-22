using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Essentium3D.HAL.Builder.Wrapper;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Factory.Interfaces;
using Essentium3D.Agito.Messaging;
namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class AxisFactory : IFactory<Axis>
    {
        #region Singleton
        private static AxisFactory instance = new AxisFactory();
        static AxisFactory()
        {
        }
        private AxisFactory()
        {
        }

        public static AxisFactory Instance
        {
            get
            {
                return instance;
            }
            
        }
        #endregion
        public Axis Create(string propertiesConfigurationFile, Messenger messenger) {
            return new Axis(propertiesConfigurationFile,messenger);
        }

    }
}
