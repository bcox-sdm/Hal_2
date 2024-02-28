using Common;
using System;

namespace CommonApp
{
    public class FilePaths : FilePathCommon
    {
        public static string CONFIG_FOLDER = "ConfigurationFiles\\ConfigurationFiles_DED\\";
        public static string CONFIG_FOLDER_NEW = "ConfigurationFiles\\ConfigurationFiles_DED_NEW\\";
        public static string MISC_VIDEO_FOLDER = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    }
}
