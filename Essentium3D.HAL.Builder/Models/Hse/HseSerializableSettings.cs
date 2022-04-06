using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Essentium3D.HAL.Builder.Models
{
    public class HseSerializableSettings<T> : SerializableSettings<T> where T : class, ISerializableSettings, new()
    {
        // JJF -- Get rid of poor-mans abstract pattern. replace with abstract 
        protected readonly string OverrideError = "Must override";

        public HseSerializableSettings(string file) : base(file)
        {
            SetDefaults();
        }

        public HseSerializableSettings()
        {
            SetDefaults();
        }

        private void SetDefaults()
        {
            JsonConverterSettings = new JsonSerializerSettings()
            {
                Converters = new JsonConverter[] { new StringEnumConverter(), },
                MissingMemberHandling = MissingMemberHandling.Error,
                TypeNameHandling = TypeNameHandling.None,
            };
        }
    }

    public class HseSerializableSettings : SerializableSettingsBase
    {
        public HseSerializableSettings(string file) : base(file)
        {
            SetDefaults();
        }

        public HseSerializableSettings()
        {
            SetDefaults();
        }

        private void SetDefaults()
        {
            JsonConverterSettings = new JsonSerializerSettings()
            {
                Converters = new JsonConverter[] { new StringEnumConverter(), },
                MissingMemberHandling = MissingMemberHandling.Error,
                TypeNameHandling = TypeNameHandling.None,
            };
        }
    }
}
