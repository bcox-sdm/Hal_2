using Essentium3D.Support.Models;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Essentium3D.HAL.Builder.Models
{
    public class HseSerializableSettings<T> : SerializableSettings<T> where T : SerializableSettingsBase, new()
    {
        public HseSerializableSettings(string file) : base (file)
        {

        }

        public HseSerializableSettings()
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
        public HseSerializableSettings()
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
