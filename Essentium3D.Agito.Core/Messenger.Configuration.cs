using Essentium3D.Agito.Domain.Configuration;
namespace Essentium3D.Agito.Core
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
