using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Essentium3D.Support.Extensions;
using Newtonsoft.Json.Converters;

namespace Essentium3D.Support.Models
{
    public abstract class SerializableSettings<T> : SerializableSettingsBase where T : SerializableSettingsBase, new()
    {
        public SerializableSettings(string file) : base(file)
        {

        }

        public SerializableSettings() : base()
        {

        }

        new public T Save()
        {
            return base.Save() as T;
        }

        new public T Save(string fileName)
        {
            return base.Save(fileName) as T;
        }

        public static T Load(string file)
        {
            return Load<T>(file) as T;
        }

        public static T Create(string file)
        {
            return Create<T>(file) as T;
        }

        new public static T Load(string file) 
        {
            return SerializableSettingsBase.Load<T>(file);
        }

        public static T Create(string file)
        {
            return Load<T>(file).Save<T>();
        }

        public virtual T Save(string file)
        {
            return Save(file) as T;
        }

        public virtual T Save()
        {
            return Save() as T;
        }
    }

    public abstract class SerializableSettings : SerializableSettingsBase
    {
        #region Properties


        #endregion Properties

        #region Constructor

        public SerializableSettings(string fileName) : base(fileName)
        {
        }

        public SerializableSettings() : base()
        {

        }

        #endregion Constructor

        #region Methods

        new public virtual SerializableSettings Save(string file)
        {
            var t = JsonConvert.SerializeObject(this, Formatting.Indented, JsonConverterSettings);

            FileName = FileExtensions.Clean(file);
            FileExtensions.Write(file, t);

            return this;
        }

        new public virtual SerializableSettings Save()
        {
            return Save(string.IsNullOrEmpty(FileName) ? throw new Exception($"Filename cannot be null") : FileName);
        }

        #endregion Methods
    }
}
