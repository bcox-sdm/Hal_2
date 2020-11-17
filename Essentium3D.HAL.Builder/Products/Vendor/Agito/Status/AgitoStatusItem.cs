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
        public string Value { get; internal set; }
        public string Name { get; internal set; }


        public AgitoStatusItem(Messenger msgr, string message, ConversionDelegate formatFunc)
        {
            Messenger = msgr;
            Message = message;
            FormatValue = formatFunc;
            Update("0");
        }

        public AgitoStatusItem(Axis axis, string mneumonic, ConversionDelegate formatFunc)
        {
            Messenger = axis.Messenger;
            Message = axis.PortIdChar + mneumonic;
            FormatValue = formatFunc;
            Update("0");
        }

        public void Update(string value)
        {
            Value = FormatValue(value);
        }

        /// <summary>
        /// Delegate to call the conversion 
        /// </summary>
        /// <param name="value"></param>
        public delegate string ConversionDelegate(string value);

        /// <summary>
        /// Delegate function that could be Async or sync depending of the property SyncMode
        /// </summary>
        public ConversionDelegate FormatValue;

    }
}
