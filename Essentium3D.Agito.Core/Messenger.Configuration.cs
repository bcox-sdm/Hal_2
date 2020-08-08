using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.ConfigurationReader;
using Essentium3D.Agito.Domain.Configuration;
namespace Essentium3D.Agito.Domain
{
    public partial class Messenger
    {
        /// <summary>
        /// Set the IPAdress and Controllery Type from configuration Object
        /// </summary>
        /// <param name="configuration"></param>
        public void SetParameters(MessagingConfiguration configuration)
        {
            IpAddress = configuration.IpAddress;
            AACommControllerType = configuration.AACommControllerType;
        }
    }
}
