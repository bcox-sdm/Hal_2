using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Data;
using Essentium3D.HAL.Builder.Settings;

using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Models
{
    public sealed class ToolheadFactory
    {
        #region Singleton
        private static ToolheadFactory instance = null;
        private static object padlock = new object();
        ToolheadFactory()
        {

        }

        public static ToolheadFactory Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new ToolheadFactory();
                    }
                }
                return instance;
            }
        }
        #endregion

        public AgitoToolhead Create(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, string configurationPropertiesFile)
        {
            var toolheadConfig = HseSerializableSettings.Load<ToolHeadSettings>(configurationPropertiesFile);
            return new AgitoToolhead(axes, extruder, heater, toolheadConfig);
        }

    }
}
