using Common.Events;
using System;
using System.Windows.Media;

using Brush = System.Windows.Media.Brush;
using Color = System.Windows.Media.Color;

namespace Essentium3D.Hse240.TestHMI.UserControls.Notifications
{
    public class Notification
    {
        public Guid Id { get; set; }
        public bool Resolved { get; set; } = false;

        public bool ActionTaken { get; set; } = false;

        public HseEventArgs Args { get; set; }

        public Brush NotificationColor
        {
            get
            {
                Color color;
                switch(Args.Severity)
                {
                    case ErrorSeverity.Critical:
                        color = Colors.Red;
                        break;
                    case ErrorSeverity.NonCritical:
                        color = Colors.Yellow;
                        break;
                    case ErrorSeverity.Information:
                    default:
                        color = Colors.LightGray;
                        break;
                }

                color.A = (Resolved ? (byte)0x10 : (byte)0x80);
                return new SolidColorBrush(color);
            }
        }

        public string Text => this.Args.Message;

        public Action Action { get; set; }

        public Action Dismiss { get; set; }
    }
}
