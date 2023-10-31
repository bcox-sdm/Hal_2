using Common;

namespace Essentium3D.Hse240.Models
{
    public class FilePaths : FilePathCommon
    {
#if DEBUG
        public static string CONFIG_FOLDER = "ConfigurationFiles\\ConfigurationFiles_HSE240\\"; // Use Main repository during debugging.  Config files are in repository
#else
            public static string CONFIG_FOLDER = "ConfigurationFiles\\";
#endif

    }
}
