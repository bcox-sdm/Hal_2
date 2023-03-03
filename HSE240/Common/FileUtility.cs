using System;
using System.IO;
using System.Reflection;

namespace Common
{
    public class FileUtility
        // utilities to make handling files easier
    {
        private static string CorpName = "Stratasys";
        private static string ProjName = "Vulcan";

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        public FileUtility()
        {
            _log = log4net.LogManager.GetLogger("FileUtility");
        }

        public string GetAppDataPath(string filePath)
        {
            if (Path.IsPathRooted(filePath) == false)
            {
                return Path.Combine(GetAppDataFolder(), filePath);
            }
            else
            {
                return filePath;
            }
        }

        public string GetMyDocumentsPath(string filePath)
        {
            if (Path.IsPathRooted(filePath) == false)
            {
                return Path.Combine(GetMyDocumentsFolder(), filePath);
            }
            else
            {
                return filePath;
            }
        }

        public string GetExecutablePath(string filePath)
        {
            if (Path.IsPathRooted(filePath) == false)
            {
                return Path.Combine(GetExecutableFolder(), filePath);
            }
            else
            {
                return filePath;
            }
        }

        public static string GetAppDataFolder()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            path = Path.Combine(path, CorpName);
            // path = Path.Combine(path, "VulcanLabs");
            path = Path.Combine(path, ProjName);
            Directory.CreateDirectory(path);						// Make sure the folder exists
            return path;
        }

        public static string GetMyDocumentsFolder()
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            path = Path.Combine(path, CorpName);
            // path = Path.Combine(path, "VulcanLabs");
            path = Path.Combine(path, ProjName);
            Directory.CreateDirectory(path);						// Make sure the folder exists
            return path;
        }

        public static string GetExecutableFolder()
        {
            string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase);
            path = Path.Combine(path, CorpName);
            // path = Path.Combine(path, "VulcanLabs");
            path = Path.Combine(path, ProjName);
            Directory.CreateDirectory(path);						// Make sure the folder exists
            return path;
        }

        public void VersionAndMoveFile(string filePath)
        // add version string to file name and move to new path
        {
            if (File.Exists(filePath))
            {
                string newPath = 
                    Path.Combine(
                        Path.GetDirectoryName(filePath),
                        string.Concat(
                            Path.GetFileNameWithoutExtension(filePath),
                            "_",
                            DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                            Path.GetExtension(filePath)
                        )
                    );
                File.Move(filePath, newPath);
            }
        }

    }
}
