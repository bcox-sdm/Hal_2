using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Essentium3D.HAL.Builder.Domain
{
    static class ConfigurationFileManager
    {
        public static T LoadConfigurationFile<T> (string fileName)
        {
            if (File.Exists(fileName))
            {
                //TODO: Check if is the latest, if not update to latest
                JsonSerializerSettings settings = new JsonSerializerSettings
                {
                    MissingMemberHandling = MissingMemberHandling.Error
                };
                T result = JsonConvert.DeserializeObject<T>(File.ReadAllText(fileName), settings);
                return result;
            }
            else
            {
                //TODO: Create Default file
                throw new FileNotFoundException($"{fileName} does not exists");
            }
        }
    }
}
