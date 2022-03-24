using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Settings;
using System.Collections.Generic;
using Essentium3D.Support.Models;
using System;

namespace Essentium3D.HAL.Builder.Models
{
    public sealed class ToolheadFactory
    {
        // Simpler thread safe singleton https://csharpindepth.com/Articles/Singleton
        public ToolheadFactory Instance { get; } = new ToolheadFactory();

        private ToolheadFactory()
        {

        }

        public AgitoToolhead Create(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, string configurationPropertiesFile)
        {
            var toolheadConfig = SerializableSettingsBase.Load<ToolHeadSettings>(configurationPropertiesFile);

            return new AgitoToolhead(axes, extruder, heater, toolheadConfig);
        }
    }
}
