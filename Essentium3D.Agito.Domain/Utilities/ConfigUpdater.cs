using Essentium3D.Agito.Domain.Interfaces;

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
        public static string UpdateConfig<T>(string currentConfigFile, T defaultConfig)
            where T : IConfigParameters, new()
        {
            // Backup file, overwrite any older config backups
            File.Copy(currentConfigFile, currentConfigFile + ".bak", true);

            // Read in JSON from current config
            string currentConfigJson = File.ReadAllText(currentConfigFile);

            // Read in file as Anonymous Type
            Dictionary<string, object> currentConfig =
                JsonConvert.DeserializeObject<Dictionary<string, object>>(currentConfigJson);

            PropertyInfo[] defaultProperties = defaultConfig.GetType().GetProperties();

            // build a report of changes on upgrades
            string addReport = "Added:\n";
            string removeReport = "Removed:\n";
            string convertReport = "Converted:\n";

            // add new config fields with default values (ignore upgradeConverter property in configs as it shouldn't be serialized)
            foreach (PropertyInfo PI in defaultProperties.Where(pi =>
                !currentConfig.ContainsKey(pi.Name) & pi.Name != "UpgradeConverter"))
            {
                currentConfig.Add(PI.Name, PI.GetValue(defaultConfig));
                addReport += $"\"{PI.Name}\": {PI.GetValue(defaultConfig)}\n";
            }

            List<string> keys = currentConfig.Keys.ToList();

            // convert applicable fields
            foreach (string key in keys.Where(key => defaultProperties.All(pi => pi.Name != key))
                .Where(key => defaultConfig.UpgradeConverter.ContainsKey(key)))
            {
                (string newKey, object newVal) = defaultConfig.UpgradeConverter[key](currentConfig);
                convertReport += $"\"{key}\": {currentConfig[key]} --> {newKey}: {newVal}";
                currentConfig[newKey] = newVal;
            }

            // remove fields not present in original config
            foreach (string key in keys.Where(key => defaultProperties.All(pi => pi.Name != key)))
            {
                removeReport += $"\"{key}\": {currentConfig[key]}\n";
                currentConfig.Remove(key);
            }

            File.WriteAllText(currentConfigFile + ".report.txt", $"{addReport}\n{removeReport}\n{convertReport}");

            return JsonConvert.SerializeObject(currentConfig, Formatting.Indented);
        }

        public static T CreateDefaultFile<T>(string configurationPropertiesFile) where T : IConfigParameters, new()
        {
            Console.WriteLine($"Creating Default JSON Config: {configurationPropertiesFile}");

            // use calling assembly because we want any client to be able to update configs
            Assembly assembly = Assembly.GetCallingAssembly();

            var names = assembly.GetManifestResourceNames();
            string resourceName = assembly.GetManifestResourceNames()
                .Single(str => str.EndsWith("." + Path.GetFileName(configurationPropertiesFile)));
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            using (StreamReader reader = new StreamReader(stream ??
                                                          throw new InvalidOperationException(
                                                              $"Missing Default Configuration for {Path.GetFileName(configurationPropertiesFile)}"))
            )
            {
                string defaultConfig = reader.ReadToEnd();
                File.WriteAllText(configurationPropertiesFile, defaultConfig);
                Console.WriteLine("JSON Config Created");

                return JsonConvert.DeserializeObject<T>(defaultConfig);
            }
        }

        public static T LoadAndUpdate<T>(string configurationPropertiesFile) where T : IConfigParameters, new()
        {
            T config;

            try
            {
                JsonSerializerSettings settings = new JsonSerializerSettings
                {
                    MissingMemberHandling = MissingMemberHandling.Error
                };
                string temp = File.ReadAllText(configurationPropertiesFile); // Alexi Changed for bug, get rid of temp Variable.
                config = JsonConvert.DeserializeObject<T>(temp, settings);
            }
            catch (JsonSerializationException ex)
            {
                Console.WriteLine($"Updating JSON Config: {configurationPropertiesFile}");

                // use calling assembly because we want any client to be able to update configs
                Assembly assembly = Assembly.GetCallingAssembly();

                string resourceName = assembly.GetManifestResourceNames()
                    .Single(str => str.EndsWith(Path.GetFileName(configurationPropertiesFile)));
                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                using (StreamReader reader = new StreamReader(stream ??
                                                              throw new InvalidOperationException(
                                                                  $"Missing Default Configuration for {Path.GetFileName(configurationPropertiesFile)}"))
                )
                {
                    string result = reader.ReadToEnd();
                    T defaultConfig = JsonConvert.DeserializeObject<T>(result);
                    string updatedJson = UpdateConfig(configurationPropertiesFile, defaultConfig);
                    config = JsonConvert.DeserializeObject<T>(updatedJson);
                    File.WriteAllText(configurationPropertiesFile, updatedJson);
                    Console.WriteLine("JSON Config Updated");
                }
            }

            return config;
        }
    }
}