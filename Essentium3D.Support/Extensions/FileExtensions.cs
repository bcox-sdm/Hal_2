using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Essentium3D.Support.Extensions
{
    public static class FileExtensions
    {
        private static readonly object _lock = new object();

        /// <summary>
        /// Removes extra slashes from the specified file or directory name.
        /// </summary>
        public static string Clean(string absFileName)
        {
            lock (_lock)
            {
                try
                {
                    return Path.GetFullPath(absFileName);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Clean Exception: {ex}");
                    // GetFullPath will fail if there is no access permission to the path. 
                    // We can still get the path the slower way. 
                }
                try
                {
                    var fileName = Path.GetFileName(absFileName);
                    var path = Path.GetDirectoryName(absFileName);
                    var newFilename = Path.Combine(path, fileName).Replace("\\\\", "\\");

                    return Path.GetFullPath(newFilename);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Clean Exception: {ex}");
                    return null;
                }
            }
        }

        /// <summary>
        /// Creates a directory from the specified directory. If a file name is specified, the directory portion will be used instead.
        /// </summary>
        /// <param name="directory">Specifiy a file name or a directory name.</param>
        public static string CreateDirectory(string directory)
        {
            lock (_lock)
            {
                if (string.IsNullOrEmpty(directory))
                {
                    return directory;
                }
                if (!Directory.Exists(Path.GetDirectoryName(directory)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(directory));
                }

                return directory;
            }
        }

        /// <summary>
        /// Create and write the specified lines to the file.
        /// </summary>
        public static void Write(string absFileName, IEnumerable<string> lines)
        {
            lock (_lock)
            {
                CreateDirectory(absFileName);

                File.WriteAllLines(absFileName, lines);
            }
        }

        /// <summary>
        /// Create and write the specified text to the file.
        /// </summary>
        public static void Write(string absFileName, string text)
        {
            lock (_lock)
            {
                if (string.IsNullOrEmpty(absFileName))
                {
                    return;
                }
                if (!Directory.Exists(Path.GetDirectoryName(absFileName)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(absFileName));
                }

                File.WriteAllText(absFileName, text);
            }
        }

        /// <summary>
        /// Creates a unique backup file in the specified directory.
        /// </summary>
        public static bool CreateBackupFileInFolder(string absoluteFileName, int maxUniqueFileNames = int.MaxValue)
        {
            lock (_lock)
            {
                if (File.Exists(absoluteFileName))
                {
                    var fileName = string.Empty;
                    var folderBackup = @"\Backup\" + Path.GetFileNameWithoutExtension(absoluteFileName) + @"\";
                    var extBak = ".bak";

                    fileName = InsertFileSuffix(absoluteFileName, "_" + DateTime.Now.ToString("MM'-'dd'-'yyyy"));      
                    fileName = Path.GetDirectoryName(fileName) + folderBackup + Path.GetFileName(fileName) + extBak;    
                    fileName = CreateUniqueAbsFileName(fileName, maxUniqueFileNames);     
                    
                    Directory.CreateDirectory(Path.GetDirectoryName(fileName));
                    File.Copy(absoluteFileName, fileName, true);                                                       

                    return true;
                }
                else
                {
                    return false;                                                                                      
                }
            }
        }

        /// <summary>
        /// Inserts the specified suffix between the file name and the extension. 
        /// </summary>
        public static string InsertFileSuffix(string filename, string suffix)
        {
            lock (_lock)
            {
                var directory = Path.GetDirectoryName(filename);
                var name = Path.GetFileNameWithoutExtension(filename);
                var extension = Path.GetExtension(filename);

                return Path.Combine(directory, String.Concat(name, suffix, extension));
            }
        }

        /// <summary>
        /// Returns a unique file name in the format fileName(0).ext.
        /// </summary>
        public static string CreateUniqueAbsFileName(string absoluteFileName, int maxUniqueFileNames = int.MaxValue)
        {
            lock (_lock)
            {
                if (!File.Exists(absoluteFileName))
                {
                    return absoluteFileName;
                }

                var testPath = absoluteFileName;
                var i = 0;

                while (File.Exists(testPath) && i <= maxUniqueFileNames)
                {
                    var suffix = "(" + (++i).ToString() + ")";

                    testPath = InsertFileSuffix(absoluteFileName, suffix);
                }

                Directory.CreateDirectory(Path.GetDirectoryName(testPath));

                return testPath;
            }
        }

        /// <summary>
        /// Returns true if the specified file exists.
        /// </summary>
        public static bool Exists(string absFileName)
        {
            lock (_lock)
            {
                try
                {
                    // File.Exists() returns false if the file exists but caller lacks permission to read it.
                    // To resolve this issue, we can check directory names if the file is not initially found.
                    // Reference: https://stackoverflow.com/questions/38960/how-to-find-out-if-a-file-exists-in-c-sharp-net

                    if (File.Exists(absFileName)) 
                    {
                        return true;
                    }

                    var fileName = Path.GetFileName(absFileName);
                    var path = Path.GetDirectoryName(absFileName);
                    var files = new DirectoryInfo(path).GetFiles();

                    return files.Any(t => t.Name == fileName);
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Alias for <see cref="File.ReadAllText(string)"/>.
        /// </summary>
        public static string ReadAll(string filename)
        {
            lock (_lock)
            {
                string test = File.ReadAllText(filename); 
                return File.ReadAllText(filename);
            }
        }
    }
}
