using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Essentium3D.Agito.Domain
{
    public class AgitoSerializableSettings<T> : SerializableSettings<T> where T : class, ISerializableSettings, new()
    {
        protected readonly string OverrideError = "Must override";

        public AgitoSerializableSettings(string file) : base(file)
        {
            SetDefaults();
        }

        public AgitoSerializableSettings()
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
