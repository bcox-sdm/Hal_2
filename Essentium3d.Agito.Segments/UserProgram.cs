using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3d.Agito.Segments
{
    public static class UserProgram
    { 
        /// <summary>
        /// Get Segments from .UserProg.txt file
        /// </summary>
        /// <param name="path"></param>
        public static List<CNCSegment> ConvertToSegments(string path)
        {
            List<CNCSegment> Segments = new List<CNCSegment>();
            CNCSegment currentSegment = null;

            //Read each line of file
            //TODO: Allow windowing on UserParam file reading
            foreach (var line in File.ReadLines(path))
            {

                //Ignore Comments
                var command = line;
                if (command.StartsWith("//"))
                    continue;

                //Trim Comments
                int start = command.IndexOf('/', 0);
                if (start >= 0)
                {
                    command = command.Remove(start);
                }

                //Check for type
                if (command.StartsWith("ACNCAPushType"))
                {
                    string[] strParts = command.Split(',');
                    try
                    {
                        int encryptedType = Convert.ToInt32(strParts.Last());
                        CNCSegment newSegment = new CNCSegment(encryptedType);
                        // TODO: check if previous segment was completed correctly
                        Segments.Add(newSegment);
                        currentSegment = Segments.Last();
                        continue;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                        Console.WriteLine($"Error in Line{line}"); //Go To Abort
                    }
                }

                //Add Parameters
                if (line.StartsWith("ACNCAPushParam"))
                {
                    try
                    {
                        if (currentSegment == null)
                            throw new NullReferenceException($"Error on Line: {line}, Missing ACNCAPushType before ACNCAPushParam command");
                        string[] strParts = command.Split(',');
                        int parameter = Convert.ToInt32(strParts.Last());
                        currentSegment.Parameters.Add(parameter);
                        continue;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                        Console.WriteLine($"Error in Line{line}"); //Go To Abort
                    }
                }
            }
            return Segments;
        }
    }
}
