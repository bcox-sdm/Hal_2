using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Interfaces;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Status
{
    public class AgitoStatusItem<T> : IStatusItem<T>, IAgitoStatusItemBase
    {
        public Messenger Messenger { get; private set; }
        public string Message { get; private set; }
        public int RawValue { get; private set; }
        public T Value { get; private set; }
        public string Name { get; internal set; }

        public AgitoStatusItem(Messenger msgr, string message, ConversionDelegate convertFunc)
        {
            Messenger = msgr;
            Message = message;
            ConvertValue = convertFunc;
            Update(0);
        }

        public AgitoStatusItem(Axis axis, string mnemonic, ConversionDelegate convertFunc)
        {
            Messenger = axis.Messenger;
            Message = axis.PortIdChar + mnemonic;
            ConvertValue = convertFunc;
            Update(0);
        }

        public void Update(int value)
        {
            RawValue = value;
            Value = ConvertValue(RawValue);
        }

        /// <summary>
        /// Delegate to call the conversion 
        /// </summary>
        /// <param name="value"></param>
        public delegate T ConversionDelegate(int value);

        /// <summary>
        /// Delegate function that could be Async or sync depending of the property SyncMode
        /// </summary>
        private readonly ConversionDelegate ConvertValue;

    }
}
