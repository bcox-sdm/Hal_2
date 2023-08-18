using Essentium3D.Internal.Domain.Interfaces.Utils;
using Newtonsoft.Json;
using NLog.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Essentium3D.Internal.Domain.Utils
{
    public class ObjectEncoder<T> : IObjectEncoder<T> where T : class
    {

        private readonly byte[] _key;
        private readonly byte[] _IV;

        public ObjectEncoder(string key, string IV)
        {
            _key = Encoding.ASCII.GetBytes(key);
            _IV = Encoding.ASCII.GetBytes(IV);
        }

        public T DecodeFromString(string aString)
        {
            T result = null;
            try
            {
                using (AesManaged aes = new AesManaged())
                {
                    ICryptoTransform decryptor = aes.CreateDecryptor(_key, _IV);
                    byte[] bytes = Convert.FromBase64String(aString);
                    using (MemoryStream ms = new MemoryStream(bytes))
                    {
                        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader reader = new StreamReader(cs))
                            {
                                result = JsonConvert.DeserializeObject<T>(reader.ReadToEnd());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DecodeFromString exception: {ex}");
            }
            return result;
        }


        public string EncodeToString(T anObject)
        {
            try
            {
                var jsonObj = JsonConvert.SerializeObject(anObject);
                using (AesManaged aes = new AesManaged())
                {
                    ICryptoTransform encryptor = aes.CreateEncryptor(_key, _IV);

                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        {
                            using (StreamWriter sw = new StreamWriter(cs))
                                sw.Write(jsonObj);
                            
                            return Convert.ToBase64String(ms.ToArray());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EncodeToString exception: {ex}");
            }
            return string.Empty;
        }
    }
}
