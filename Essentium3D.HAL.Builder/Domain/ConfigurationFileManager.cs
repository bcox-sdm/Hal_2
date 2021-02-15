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
                Regex discriminator = new Regex("^Could not find member '[^']*' on object of type '[^']*'");
                List<string> messages = new List<string>();

                JsonSerializerSettings settings = new JsonSerializerSettings
                {
                    MissingMemberHandling = MissingMemberHandling.Error,
                    Error = (sender, args) =>
                    {
                        if (discriminator.IsMatch(args.ErrorContext.Error.Message))
                        {
                        args.ErrorContext.Handled = true;
                        messages.Add($"Property {args.ErrorContext.Member} " +
                            $"({ args.ErrorContext.Path}) is not defined on objects of " +
                            $"'{args.CurrentObject.GetType().Name}' class.");
                        }
                    } 
                };
                return JsonConvert.DeserializeObject<T>(File.ReadAllText(fileName), settings);
                
            }
            else
            {
                //TODO: Create Default file
                throw new FileNotFoundException($"{fileName} does not exists");
            }
        }
    }
}
