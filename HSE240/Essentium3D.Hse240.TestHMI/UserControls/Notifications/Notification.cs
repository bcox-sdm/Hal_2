using CommonApp;
using System;
using System.Drawing;
using System.Windows.Diagnostics;

namespace Essentium3D.Hse240.TestHMI.UserControls.Notifications
{
    public class Notification
    {
        public bool Resolved { get; set; } = false;

        public HseEventArgs Args { get; set; }

        public Color NotificationColor
        {
            get
            {
                Color color;
                switch(Args.Severity)
                {
                    case ErrorSeverity.Critical:
                        color = Color.Red; 
                        break;
                    case ErrorSeverity.NonCritical:
                        color = Color.Blue;
                        break;
                    case ErrorSeverity.Information:
                    default: 
                        color = Color.Cornsilk;
                        break;
                }

                return color;
            }
        }

        public string Text => this.Args.Message;

        public Action Action { get; set; }
    }
}
