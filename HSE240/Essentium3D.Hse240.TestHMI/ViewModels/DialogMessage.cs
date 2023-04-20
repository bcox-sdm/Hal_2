using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{

    public enum MessageType
    { 
        Error, 
        Warning, 
        Information,
    }
    public class DialogMessage
    {
        public DialogMessage(string message , string title, MessageType type = MessageType.Information)
        {
            Title = title;
            Message = message;
            Type = type;
        }
        public string Title { get; set; }
        public string Message { get; set; }
        public MessageType Type { get; set; }
    }

    
}
