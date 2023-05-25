using Microsoft.AspNetCore.Builder;

namespace Essentium3D.Hse.Models
{
    public class HseFilePathCommon
    {
        #if DEBUG
            public static string CONFIG_BASE_PATH = @"..\\..\\"; // Use Main repository during debugging.  Config files are in repository
        #else
            public static string CONFIG_BASE_PATH = @"c:\\Essentium\\"; //  Normal folder c:\essentium
        #endif
        public static string ESSENTIUM_FOLDER = @"c:\\Essentium\\";
        public static string LOG_DATA_FOLDER = @"LoggingData\\";
        public static string AGITO_FOLDER = @"Agito\\";
        public static string AXES_FOLDER = @"Axes\\";
        public static string FEATURES_FOLDER = @"Features\\";
        public static string BED_MAP_LOG_FOLDER = $@"{ESSENTIUM_FOLDER}BedMapLog\\";
        public static string COMMON_CONFIG_FOLDER = $@"{ESSENTIUM_FOLDER}ConfigurationFiles_Common\\";
    }
}
