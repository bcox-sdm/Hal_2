using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain.Enum;
using Essentium3D.Agito.Messaging;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Factory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class InitialValuesFactory : IFactory<InitialCncValuesConfiguration>
    {
        #region Singleton
        private static InitialValuesFactory instance = new InitialValuesFactory();
        static InitialValuesFactory()
        {
        }
        private InitialValuesFactory()
        {
        }

        public static InitialValuesFactory Instance
        {
            get
            {
                return instance;
            }

        }
        #endregion

        #region Consts
        private const string DEFAULTXMLFILENAMESPACE = "/InitialValues/{0}";
        private const string JERK = "Jerk";
        private const string MAXACCEL = "MaxAccel";
        private const string SPEEDPERCENT = "SpeedPercent";
        private const string COMPUTERBUFFERSIZE = "ComputerBufferSize";
        

        private const string MAXDECEL = "MaxDecel";
        private const string USERUNITS = "UserUnits";
        private const string CORNER_AXISACCELERATION = "Corner/AxisAcceleration";
        private const string CORNER_AXISACCELERATIONLIMITTYPE = "Corner/AxisAccelerationLimitType";
        private const string CORNER_MINIMALANGLEFORCORNER = "Corner/MinimalAngleForCorner";
        private const string CORNER_RADIUSMETHOD = "Corner/RadiusMethod";
        private const string CORNER_RADIUSORERROR = "Corner/RadiusOrError";
        private const string CORNER_TYPE = "Corner/Type";

        private const string TOOLHEAD = "ToolHead";
        private const string JUMPVELOCITES = "JumpVelocites";
        private const string MAxAxisACCELERATION = "MaxAxisAcceleration";

        private const string AXIS = "Axis";
        private const string VALUE = "Value";
        private const string ID = "Id";
        

        #endregion

        public InitialCncValuesConfiguration Create(string InitialConfigurationFile, Messenger messenger)
        {
            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL(XMLConfigurationParameters.CONFIGURATION_DEFAULT_DLL, $"{XMLConfigurationParameters.CONFIGURATION_ROOT_FOLDER}.{InitialConfigurationFile}");

            InitialCncValuesConfiguration result = new InitialCncValuesConfiguration();

            result.Jerk = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", JERK)));
            result.MaxAcceleration = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", MAXACCEL)));
            result.MaxDeceleration = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", MAXDECEL)));
            result.SpeedPercent = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", SPEEDPERCENT)));
            result.Units = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", USERUNITS));
            result.Corner = new InitialValuesCornerConfiguration();
            result.ComputerBufferSize = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", COMPUTERBUFFERSIZE)));
            
            result.Corner.AxisAcceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", CORNER_AXISACCELERATION)));
            result.Corner.LimitType = (AxisAccelerationLimitType)int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", CORNER_AXISACCELERATIONLIMITTYPE)));
            result.Corner.MinimalAngle = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", CORNER_MINIMALANGLEFORCORNER)));
            result.Corner.RadiusMethod = (RadiusMethod)int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", CORNER_RADIUSMETHOD)));
            result.Corner.RadiusOnError = (RadiusOnError)int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", CORNER_RADIUSORERROR)));
            result.Corner.Type = (CornerType)int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", CORNER_TYPE)));


            XmlNodeList nodeList = ConfigurationFileReader.Instance.GetValuesListFromXPath(configurationDocument, DEFAULTXMLFILENAMESPACE.Replace("{0}", TOOLHEAD));
            result.ToolHeads = new List<InitialValuesToolHeadConfiguration>();
            foreach (XmlNode node in nodeList)
            {
                InitialValuesToolHeadConfiguration toolhead = new InitialValuesToolHeadConfiguration();
                toolhead.JumpVelocities = new List<InitialConfigurationAxisValue>();
                toolhead.MaxAxisAcceleration = new List<InitialConfigurationAxisValue>();
                foreach (XmlNode child in node.SelectNodes(JUMPVELOCITES))
                {
                    InitialConfigurationAxisValue value = new InitialConfigurationAxisValue();
                    value.Axis = child.SelectSingleNode(AXIS).InnerText;
                    value.Value = double.Parse( child.SelectSingleNode(VALUE).InnerText);
                    toolhead.JumpVelocities.Add(value);
                }

                foreach (XmlNode child in node.SelectNodes(MAxAxisACCELERATION))
                {
                    InitialConfigurationAxisValue value = new InitialConfigurationAxisValue();
                    value.Axis = child.SelectSingleNode(AXIS).InnerText;
                    value.Value = double.Parse(child.SelectSingleNode(VALUE).InnerText);
                    toolhead.MaxAxisAcceleration.Add(value);
                }
                toolhead.Id = int.Parse(node.SelectSingleNode(ID).InnerText);
                result.ToolHeads.Add(toolhead);
            }
            return result;
        }
    }
}
