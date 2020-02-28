using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;

namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class CNCAxisRegisterFactory
    {
        #region Singleton
        private static CNCAxisRegisterFactory instance = null;
        private static object padlock = new object();
        CNCAxisRegisterFactory()
        {

        }

        public static CNCAxisRegisterFactory Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new CNCAxisRegisterFactory();
                    }
                }
                return instance;
            }
        }
        #endregion

        public void SetCNCAxisRegistersList(string configurationPropertiesFile, List<Register> inputRegisters, CNCAxis axis, string defaultXmlFileNamespace = "/{0}/{1}")
        {
            
            
            XmlDocument registersDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL(XMLConfigurationParameters.CONFIGURATION_DEFAULT_DLL, $"{XMLConfigurationParameters.CONFIGURATION_ROOT_FOLDER}.{configurationPropertiesFile}");
            XmlNode parentNode = ConfigurationFileReader.Instance.GetNodeFromXPath(registersDocument, defaultXmlFileNamespace);
            foreach (XmlNode node in parentNode.ChildNodes)
            {
                Register register = inputRegisters.Where(r => r.Name == node.InnerText.Trim()).FirstOrDefault();
                axis.Registers.Add(register);
            }

            
        }
    }
}
