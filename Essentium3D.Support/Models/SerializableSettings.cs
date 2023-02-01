using System.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Essentium3D.Support.Extensions;
using Newtonsoft.Json.Converters;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public abstract class SerializableSettings<T> : SerializableSettings where T : class, ISerializableSettings, new()
    {
        public SerializableSettings(string file) : base(file)
        {

        }

        public SerializableSettings() : base()
        {

        }

        public static T Load(string file)
        {
            return SerializableSettingsBase.Load<T>(file);
        }

        public static T Create(string file)
        {
            var t = new T();

            t.Save(file);

            return t;
        }

        public static T Bootstrap(string file)
        {
            var t = Load(file);

            t.Save();

            return t;
        }

        public T Load()
        {
            if (File.IsNullOrEmpty())
            {
                throw new Exception($"Filename cannot be null");
            }

            return SerializableSettingsBase.Load<T>(File);
        }

        public T Refresh()
        {
            var properties = GetType().GetProperties().Where(p => p.CanWrite);
            var load = Load();

            foreach (var property in properties)
            {
                var value = property.GetValue(load);

                property.SetValue(this, value);
            }

            return this as T;
        }

        new public T Backup(string file)
        {
            return base.Backup(file) as T;
        }

        new public T Backup()
        {
            return base.Backup() as T;
        }

        new public T Save()
        {
            return base.Save() as T;
        }

        new public T Save(string file)
        {
            return base.Save(file) as T;
        }
    }

    public abstract class SerializableSettings : SerializableSettingsBase
    {
        #region Constructor

        public SerializableSettings(string file) : base(file)
        {
        }

        public SerializableSettings() : base()
        {

        }

        #endregion Constructor

        #region Methods

        new public static SerializableSettings Load<T>(string file) where T : class, ISerializableSettings, new()
        {
            return SerializableSettingsBase.Load<T>(file) as SerializableSettings;
        }

        new public virtual SerializableSettings Backup(string file)
        {
            base.Backup(file);

            return this;
        }

        new public virtual SerializableSettings Backup()
        {
            base.Backup();

            return this;
        }

        new public virtual SerializableSettings Save(string file)
        {
            var t = JsonConvert.SerializeObject(this, Formatting.Indented, JsonConverterSettings);

            File = FileExtensions.Clean(file);
            FileExtensions.Write(file, t);

            return this;
        }

        new public virtual SerializableSettings Save()
        {
            return Save(string.IsNullOrEmpty(File) ? throw new Exception($"Filename cannot be null") : File);
        }

        #endregion Methods
    }
}
