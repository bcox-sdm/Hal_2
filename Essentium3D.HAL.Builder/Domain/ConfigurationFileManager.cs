using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.HAL.Builder.ErrorHandler;
using Newtonsoft.Json;
using System;
using System.IO;

namespace Essentium3D.HAL.Builder.Domain
{
    static class ConfigurationFileManager
    {
        public static T LoadConfigurationFile<T>(string fileName) where T : IConfigParameters, new()
        {
            // if we don't have any existing config create default config and return it
            if (!File.Exists(fileName)) return ConfigUpdater.CreateDefaultFile<T>(fileName); 

            try
            {
                T result = ConfigUpdater.LoadAndUpdate<T>(fileName);
                return result;
            }
            catch (Exception ex)
            {
                throw new HALException($"On File:{fileName}", ex);
            }
        }
    }
}