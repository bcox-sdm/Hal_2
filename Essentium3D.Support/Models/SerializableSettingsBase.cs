using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Extensions;
using Newtonsoft.Json.Converters;

namespace Essentium3D.Support.Models
{
    public abstract class SerializableSettingsBase : ISerializableSettings
    {
        #region Properties

        protected static JsonSerializerSettings DefaultJsonConverterSettings { get; } = GetDefaultJsonSettings();

        protected static JsonSerializerSettings JsonConverterSettings { get; set; } = GetDefaultJsonSettings();

        public virtual string FileName { get; set; }

        #endregion Properties

        #region Constructor

        public SerializableSettingsBase(string fileName)
        {
            FileName = FileExtensions.Clean(fileName) ?? throw new Exception("Filename cannot be null or empty");
        }

        public SerializableSettingsBase()
        {

        }

        #endregion Constructor

        #region Methods

        public virtual void Save(string fileName)
        {
            FileName = FileExtensions.Clean(fileName);
            FileExtensions.Write(fileName, JsonConvert.SerializeObject(this, Formatting.Indented, JsonConverterSettings));
        }

        public virtual void Save()
        {
            Save(string.IsNullOrEmpty(FileName) ? throw new Exception($"Filename cannot be null") : FileName);
        }

        public virtual bool Backup(string fileName)
        {
            return FileExtensions.CreateBackupFileInFolder(fileName);
        }

        public virtual bool Backup()
        {
            return Backup(string.IsNullOrEmpty(FileName) ? throw new Exception($"Filename cannot be null") : FileName);
        }

        public static T Load<T>(string file) where T : new()
        {
            var exists = FileExtensions.Exists(file);

            return exists ? JsonConvert.DeserializeObject<T>(FileExtensions.ReadAll(file), JsonConverterSettings) : new T();
        }

        public static JsonSerializerSettings GetDefaultJsonSettings()
        {
            return new JsonSerializerSettings
            {
                Converters = new JsonConverter[] { new StringEnumConverter(), },
                TypeNameHandling = TypeNameHandling.None,
            };
        }

        #endregion Methods
    }
}
