using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoStatusItem : IStatusItem
    {
        public Messenger Messenger { get; set; }
        public string Message { get; internal set; }
        public string Value { get; internal set; } = "0";
        public string Name { get; internal set; }

        public void Update(string value)
        {
            Value = value;
        }

        public AgitoStatusItem(Messenger msgr, string message)
        {
            Messenger = msgr;
            Message = message;
        }


        public AgitoStatusItem(Axis axis, string mneumonic)
        {
            Messenger = axis.Messenger;
            Message = axis.PortIdChar + mneumonic;
            Value = "0";
        }


    }
}
