using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain
{
    public class HSEFilePathCommon
    {
        public static string CONFIG_BASE_PATH = "c:\\Essentium\\"; //ESSENTIUM_FOLDER; Commented due issue with null 
        public static string ESSENTIUM_FOLDER = "c:\\Essentium\\";
        public static string LOG_DATA_FOLDER = "LoggingData\\";
        public static string AGITO_FOLDER = "Agito\\";
        public static string AXES_FOLDER = "Axes\\";
        public static string FEATURES_FOLDER = "Features\\";
        public static string BED_MAP_LOG_FOLDER = $"{ESSENTIUM_FOLDER}BedMapLog\\";
        public static string COMMON_CONFIG_FOLDER = $"{ESSENTIUM_FOLDER}ConfigurationFiles_Common\\";
    }
}
