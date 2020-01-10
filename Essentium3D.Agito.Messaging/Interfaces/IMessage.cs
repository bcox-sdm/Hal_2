using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging.Enum;
namespace Essentium3D.Agito.Messaging.Interfaces
{
    public interface IMessage
    {
        string Id { get; set; }
        string Body { get; set; }
        MessageStatusType StatusType { get; }
    }
}
