using AAComm.Services;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain.Keywords
{
    /// <summary>
    /// Helper Class used to validate the keywords and limits before sending to controller.
    /// This class could also be used to perform conversion of data types <typeparamref name="T"/> from or to Int32
    /// </summary>
    internal class Keyword<T>
    {
        /// <summary>
        /// Contains all information extracted from Agito Keywords, use:
        /// IngoData.
        /// </summary>
        public MessageData InfoData { get; }

       /// <summary>
       /// 
       /// </summary>
       /// <param name="response"></param>
       /// <returns></returns>
        public static T GetValueFromResponse (AACommEventArgs response)
        {
            int result;
            bool isParseOk = Int32.TryParse(response.MsgReceived, out result);
            if (isParseOk)
                return ConvertFromInt32(result);
            else
            {
                string msgReceived = response.MsgReceived;
                string msgReceivedSafe = "[";

                foreach (char b in Encoding.ASCII.GetBytes(msgReceived))
                {
                    if (Char.IsLetterOrDigit(b) || b == '[' || b == ']')
                    {
                        msgReceivedSafe += b;
                    }
                    else
                    {
                        msgReceivedSafe += $"\\x{(byte)b:X2}";
                    }
                }

                msgReceivedSafe += "]";

                throw new AgitoException(AgitoWrapperErrorCodes.KEYWORD_PARSE_ERROR, $"Conversion to Int32 error, value to parse: {msgReceivedSafe}");
            }
        }

        /// <summary>
        /// Returns if Command is Ok in Motion
        /// </summary>
        public bool OkInMotion => InfoData.OKInMotion;

        /// <summary>
        /// Returns if Command is Ok in MotorOn
        /// </summary>
        public bool OkInMotorOn => InfoData.OKMotorOn;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int SetValueForMessage(T value)
        {
            
            if(InfoData.ReadOnly)
                    throw new AgitoException(AgitoWrapperErrorCodes.KEYWORD_READ_ONLY, $"{this} is readonly");
            if (!CheckLimits(value))
                    throw new AgitoException(AgitoWrapperErrorCodes.KEYWORD_OUT_LIMITS, $"value = {value} is out of keyword {this} limits");
            //Check UserUnits
            return Convert.ToInt32(value); 
        }

        public int GetCANCode()
        {
            return InfoData.CANCode;
        }
            
        private static T ConvertFromInt32(int value)
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }

        /// <summary>
        /// Check if <paramref name="value"/> is in the limits of the accepted Agito Keyword, Returns true if Limits are Ok
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool CheckLimits(T value)
        {
            bool limitOk = true;
            int intData = Convert.ToInt32(value);
            if (intData > InfoData.MaxValue)
                limitOk = false;
            if (intData < InfoData.MinValue)
                limitOk = false;
            return limitOk;
        }

        /// <summary>
        /// Base constructor requires MessageData instance.
        /// </summary>
        /// <param name="infoData"></param>
        public Keyword(MessageData infoData)
        {
            InfoData = infoData;
        }

    }
}
