using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Essentium3D.Agito.Domain.Utilities
{
    public static class ConfigUpdater
    {
        public static string UpdateConfig<T>(string currentConfigFile, T defaultConfig) where T : new()
        {
            // Backup file, overwrite any older config backups
            System.IO.File.Copy(currentConfigFile, currentConfigFile + ".bak", true);

            // Read in JSON from current config
            string currentConfigJson = System.IO.File.ReadAllText(currentConfigFile);

            // Read in file as Anonymous Type
            Dictionary<string, object> currentConfig = JsonConvert.DeserializeObject<Dictionary<string, object>>(currentConfigJson);

            PropertyInfo[] properties = defaultConfig.GetType().GetProperties();

            foreach (PropertyInfo PI in properties)
            {
                if(!currentConfig.ContainsKey(PI.Name))
                {
                    currentConfig.Add(PI.Name, PI.GetValue(defaultConfig));
                }
            }

            var keys = currentConfig.Keys.ToList();
            foreach (string key in keys)
            {
                if(!properties.Any(pi => pi.Name == key))
                {
                    currentConfig.Remove(key);
                }
            }

            return JsonConvert.SerializeObject(currentConfig, Formatting.Indented);
        }

        public static T loadAndUpdate<T>(string configurationPropertiesFile) where T : new()
        {
            T config;

            try
            {
                JsonSerializerSettings settings = new JsonSerializerSettings();
                settings.MissingMemberHandling = MissingMemberHandling.Error;
                config = JsonConvert.DeserializeObject<T>(File.ReadAllText(configurationPropertiesFile), settings);
                Console.WriteLine(configurationPropertiesFile);
            }
            catch (JsonSerializationException _)
            {
                Console.WriteLine($"Updating JSON Config: {configurationPropertiesFile}");
                var assembly = Assembly.GetExecutingAssembly();
                string resourceName = assembly.GetManifestResourceNames().Single(str => str.EndsWith(Path.GetFileName(configurationPropertiesFile)));
                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                using (StreamReader reader = new StreamReader(stream))
                {
                    string result = reader.ReadToEnd();
                    Console.WriteLine(result);
                    T defaultConfig = JsonConvert.DeserializeObject<T>(result);
                    string updatedJson = ConfigUpdater.UpdateConfig<T>(configurationPropertiesFile, defaultConfig);
                    Console.WriteLine(updatedJson);
                    config = JsonConvert.DeserializeObject<T>(updatedJson);
                    File.WriteAllText(configurationPropertiesFile, updatedJson);
                    Console.WriteLine("JSON Config Updated");
                }
            }

            return config;
        }
    }
}
