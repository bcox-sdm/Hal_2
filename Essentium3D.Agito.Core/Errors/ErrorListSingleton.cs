using Essentium3D.Agito.Core.Configuration;
using Essentium3D.ConfigurationReader;
using System;
using System.Xml;

namespace Essentium3D.Agito.Core.Errors
{
    public sealed class ErrorListSingleton
    {
        ErrorListSingleton()
        {
            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL(XMLConfigurationParameters.CONFIGURATION_DEFAULT_DLL, $"{XMLConfigurationParameters.CONFIGURATION_ROOT_FOLDER}.ErrorConfiguration.xml");


        }
        private static readonly object padlock = new object();
        private static ErrorListSingleton instance = null;
        public static ErrorListSingleton Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (padlock)
                    {
                        if (instance == null)
                        {
                            instance = new ErrorListSingleton();
                        }
                    }
                }
                return instance;
            }
        }

        internal void FindErrorByCode(uint v)
        {
            //throw new NotImplementedException();
        }
    }
}
