using Essentium3D.Agito.Core.Configuration;
using Essentium3D.ConfigurationReader;
using System;
using System.Xml;

namespace Essentium3D.Agito.Core.Errors
{
    /// <summary>
    /// Work in Progress, missing to implement FindErrorByCode, posisble to switch to Dictionary of Error_Name is not included
    /// </summary>
    public sealed class ErrorListSingleton
    {
        /// <summary>
        /// Initialize Error List from XML ErrorConfiguration.xml
        /// </summary>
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

        /// <summary>
        /// Returns the error description by using the code
        /// </summary>
        /// <param name="v"></param>
        internal void FindErrorByCode(uint v)
        {
            //throw new NotImplementedException();
        }
    }
}
