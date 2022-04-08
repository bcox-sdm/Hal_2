using System;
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

        public virtual string File { get; set; }

        #endregion Properties

        #region Constructor

        public SerializableSettingsBase(string fileName)
        {
            File = FileExtensions.Clean(fileName) ?? throw new Exception("Filename cannot be null or empty");
        }

        public SerializableSettingsBase()
        {

        }

        #endregion Constructor

        #region Methods

        public virtual void Save(string file)
        {
            File = FileExtensions.Clean(file);

            FileExtensions.Write(file, JsonConvert.SerializeObject(this, Formatting.Indented, JsonConverterSettings));
        }

        public virtual void Save()
        {
            Save(string.IsNullOrEmpty(File) ? throw new Exception($"Filename cannot be null") : File);
        }

        public virtual bool Backup(string file)
        {
            return FileExtensions.CreateBackupFileInFolder(file);
        }

        public virtual bool Backup()
        {
            return Backup(string.IsNullOrEmpty(File) ? throw new Exception($"Filename cannot be null") : File);
        }

        public static T Deserialize<T>(string file) where T : new()
        {
            var exists = FileExtensions.Exists(file);
            var t = exists ? JsonConvert.DeserializeObject<T>(FileExtensions.ReadAll(file), JsonConverterSettings) : new T();

            return t;
        }

        public static T Load<T>(string file) where T : ISerializableSettings, new()
        {
            var t = Deserialize<T>(file);

            t.File = file;

            return t;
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
