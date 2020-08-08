using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Domain;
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

        public List<Register> CreateListFromObject(System.Type type)
        {
            List<Register> registers = new List<Register>();

            // Gets all public and static fields
            FieldInfo[] fieldInfos = type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);

            // Go through the list and only pick out the constants
            foreach (FieldInfo fieldInfo in fieldInfos)
                // IsLiteral determines if its value is written at  compile time and not changeable
                // IsInitOnly determine if the field can be set in the body of the constructor
                // For C# a field which is readonly keyword would have both true but a const field would have only IsLiteral equal to true
                if (fieldInfo.IsLiteral && !fieldInfo.IsInitOnly) 
                {
                    string name = fieldInfo.Name;
                    string code = fieldInfo.GetValue(null) as string;
                    registers.Add(new Register(name, code));
                }
            return registers;
        }
    }
}
