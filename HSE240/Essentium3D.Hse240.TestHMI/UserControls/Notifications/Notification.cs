using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.UserControls.Notifications
{

    public enum NotificationType { 
        Information,
        Alert
    }
    public class Notification
    { 
        public string Text { get; set; }

        public NotificationType Type { get; set; }

        public Action Action { get; set; }
    }
}
