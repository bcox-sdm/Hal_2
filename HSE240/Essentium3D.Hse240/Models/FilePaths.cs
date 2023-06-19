using Essentium3D.Hse.Models;

namespace Essentium3D.Hse240.Models
{
    public class FilePaths : HseFilePathCommon
    {
#if DEBUG
        public static string CONFIG_FOLDER = "ConfigurationFiles\\ConfigurationFiles_HSE240\\"; // Use Main repository during debugging.  Config files are in repository
#else
            public static string CONFIG_FOLDER = "ConfigurationFiles\\";
#endif

    }
}
