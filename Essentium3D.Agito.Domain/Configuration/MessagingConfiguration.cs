using Essentium3D.Support.Models;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class MessagingConfiguration : AgitoSerializableSettings<MessagingConfiguration>
    {
        public virtual string IpAddress { get; set; }
        public virtual ControllerType AACommControllerType { get; set; }
    }
}
