using AAComm.Services;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core.Keywords
{
    internal class KeywordParameter<T>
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
        public T GetValueFromResponse (AACommEventArgs response)
        {
            int result;
            bool isParseOk = Int32.TryParse(response.MsgReceived, out result);
            if (isParseOk)
                return ConvertFromInt32(result);
            else
                throw new AgitoException($"Conversion to Int32 error, value to parse:{response.MsgReceived}");
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int SetValueForMessage(T value)
        {
            
            if(InfoData.ReadOnly)
                    throw new InvalidOperationException($"{this} is readonly");
            if (!CheckLimits(value))
                    throw new AgitoException($"value = {value} is out of keyword {this} limits");
            //Check UserUnits
            return Convert.ToInt32(value); 
        }
            
        private static T ConvertFromInt32(int value)
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }

        /// <summary>
        /// Check if <paramref name="value"/> is in the limits of the accepted Agito Keyword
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
        public KeywordParameter(MessageData infoData)
        {
            InfoData = infoData;
            if (InfoData.IsCommand)
                throw new AgitoException($"Invalid usage of {typeof(KeywordParameter<>).Name}, not valid for Command Keywords");
        }

    }
}
