using Essentium3D.Support.Models;

using Newtonsoft.Json;

namespace Essentium3D.HAL.Builder.Models
{
    public class HseSerializableSettings : SerializableSettingsBase
    {
        public HseSerializableSettings()
        {
            JsonConverterSettings = new JsonSerializerSettings()
            {
                Converters = new JsonConverter[] { new Newtonsoft.Json.Converters.StringEnumConverter(), },
                MissingMemberHandling = MissingMemberHandling.Ignore,
                TypeNameHandling = TypeNameHandling.None,
            };
        }
    }
}