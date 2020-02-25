using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Reflection;
using System.Xml;
namespace Essentium3D.ConfigurationReader
{
    public sealed class ConfigurationFileReader
    {
        #region Singleton
        private static ConfigurationFileReader instance = null;
        private static object padlock = new object();
        ConfigurationFileReader()
        {

        }

        public static ConfigurationFileReader Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new ConfigurationFileReader();
                    }
                }
                return instance;
            }
        }
        #endregion

        #region XML Reader
        public XmlDocument ReadXMLFileFromDLL(string assemblyFilename, string resourceName)
        {
            XmlDocument xmlDocument = new XmlDocument();

            Assembly assembly = Assembly.ReflectionOnlyLoadFrom(assemblyFilename);
            Stream stream = assembly.GetManifestResourceStream(resourceName);

            if (stream != null)
            {
                StreamReader streamReader = new StreamReader(stream);
                string xml = streamReader.ReadToEnd();
                xmlDocument.LoadXml(xml);
            }
            return xmlDocument;
        }

        public string GetValueFromXPath(XmlDocument document, string xpath)
        {
            string result = document.SelectSingleNode(xpath).InnerText.Trim();
            return result;
        }

        public XmlNode GetNodeFromXPath(XmlDocument document, string xpath)
        {
            return document.SelectSingleNode(xpath);
        }

        public XmlNodeList GetValuesListFromXPath(XmlDocument document, string xpath)
        {
            XmlNodeList result = document.SelectNodes(xpath);
            return result;
        }

        public string GetValueFromXPath(XmlNode node, string xpath)
        {
            string result = node.SelectSingleNode(xpath).InnerText.Trim();
            return result;
        }

        #endregion
    }
}
