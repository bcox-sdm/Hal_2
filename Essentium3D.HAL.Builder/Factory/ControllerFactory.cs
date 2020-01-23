using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Essentium3D.HAL.Builder.Wrapper;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Messaging;
namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class ControllerFactory
    {
        #region Singleton
        private static ControllerFactory instance = new ControllerFactory();
        static ControllerFactory()
        {
        }
        private ControllerFactory()
        {
        }

        public static ControllerFactory Instance
        {
            get
            {
                return instance;
            }
            
        }
        #endregion

        public Controller Create(string propertiesConfigurationFile, List<Axis> axesList, Messenger messenger)
        {
            return new Controller(propertiesConfigurationFile, axesList, messenger);
        }

        public Controller Create(List<Axis> axesList, List<Register> registersList, Messenger messenger)
        {
            return new Controller(axesList, registersList, messenger);
        }
    }
}
