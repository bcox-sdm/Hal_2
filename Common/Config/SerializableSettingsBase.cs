using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Common.Config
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

        public static T Deserialize<T>(string file) where T : new()
        {
            var exists = FileExtensions.Exists(file);
            var t = exists ? JsonConvert.DeserializeObject<T>(FileExtensions.ReadAll(file), JsonConverterSettings) : new T();

            return t;
        }

        public static T Load<T>(string file) where T : ISerializableSettings, new()
        {
            string s = Path.GetExtension(file);
            if (Path.GetExtension(file) == "")                      // No extension, add assumed .json extension
                file += ".json";

            var t = Deserialize<T>(file);

            t.File = file;

            return t;
        }

        public static JsonSerializerSettings GetDefaultJsonSettings()
        {
            // Using option ObjectCreationHandling.Replace specifies that lists be replaced rather than appended upon deserialization. 
            // Using option MissingMemberHandling.Ignore will allow for extraneous fields to exist in the json file without raising error
            // Type name handling specifies whether to use fully qualified names of objects. 
            // StringEnumConverter allows automatic deserialization from/to string and enum. 

            return new JsonSerializerSettings
            {
                Converters = new JsonConverter[] { new StringEnumConverter(), },
                ObjectCreationHandling = ObjectCreationHandling.Replace,
                MissingMemberHandling = MissingMemberHandling.Ignore,
                TypeNameHandling = TypeNameHandling.None,
            };
        }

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

        #endregion Methods
    }
}
