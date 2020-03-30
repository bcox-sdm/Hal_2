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
    public class RegisterFactory
    {
        private string defaultXmlFileNamespace = $"/{XMLFileNamespaces.REGISTERS}/{XMLFileNamespaces.REGISTER}"; //left like this for readability purposes
        #region Singleton
        private static RegisterFactory instance = null;
        private static object padlock = new object();
        RegisterFactory()
        {

        }

        public static RegisterFactory Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new RegisterFactory();
                    }
                }
                return instance;
            }
        }
        #endregion
        
        public Register Create(string code)
        {
            return new Register(code);
        }

        public Register Create(string name, string code)
        {
            return new Register(name, code);
        }

        public Register Create(string controllerPort, ArrayType arrayType, int index)
        {
            return new Register(controllerPort, arrayType, index);
        }
        public Register Create(string name, string controllerPort, ArrayType arrayType, int index)
        {
            return new Register(name, controllerPort, arrayType, index);
        }

        public List<Register>CreateList(string registersListFile)
        {
            List<Register> registers = new List<Register>();
            string registerName = string.Empty;
            string registerCode = string.Empty;
            XmlDocument registersDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL(XMLConfigurationParameters.CONFIGURATION_DEFAULT_DLL, $"{XMLConfigurationParameters.CONFIGURATION_ROOT_FOLDER}.{registersListFile}");
            XmlNodeList nodeList = ConfigurationFileReader.Instance.GetValuesListFromXPath(registersDocument, defaultXmlFileNamespace);
            foreach(XmlNode node in nodeList)
            {
                registerName = ConfigurationFileReader.Instance.GetValueFromXPath(node, "Name");
                registerCode = ConfigurationFileReader.Instance.GetValueFromXPath(node, "Code");
                Register register = new Register(registerName, registerCode);
                registers.Add(register);
            }

            return registers;
        }
    }
}
