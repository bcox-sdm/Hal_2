using CommonApp;
using System;
using System.Drawing;
using System.Windows.Media;

using Brush = System.Windows.Media.Brush;
using Color = System.Windows.Media.Color;
using Brushes = System.Windows.Media.Brushes;

namespace Essentium3D.Hse240.TestHMI.UserControls.Notifications
{
    public class Notification
    {
        public bool Resolved { get; set; } = false;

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
                        color = Colors.Blue;
                        break;
                    case ErrorSeverity.Information:
                    default:
                        color = Colors.Cornsilk;
                        break;
                }

                color.A = (Resolved ? (byte)0x40 : (byte)0x80);
                return new SolidColorBrush(color);
            }
        }

        public string Text => this.Args.Message;

        public Action Action { get; set; }
    }
}
