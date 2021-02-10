using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core.Segments
{
    public static class SegmentsUserProgram
    { 
        /// <summary>
        /// Get Segments from .UserProg.txt file
        /// </summary>
        /// <param name="path"></param>
        public static List<CNCSegment> ConvertToSegments(string path)
        {
            List<CNCSegment> Segments = new List<CNCSegment>();
            CNCSegment currentSegment = null;

            var lineNum = 0;
            //Read each line of file
            //TODO: Allow windowing on UserParam file reading
            foreach (var line in File.ReadLines(path))
            {
                lineNum++;
                try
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
                    if(command.StartsWith("ACNCAPushType"))
                    {
                        if (Segments.Count > 0)
                            Utils.ValidateSegment(currentSegment);
                        var strParts = command.Split(',');
                        var encryptedType = Convert.ToInt32(strParts.Last());
                        Segments.Add(new CNCSegment(encryptedType));
                        currentSegment = Segments.Last();
                        continue;
                    }

                    //Add Parameters
                    if(line.StartsWith("ACNCAPushParam"))
                    {
                        if (currentSegment == null)
                            throw new NullReferenceException(
                                $"Missing ACNCAPushType before ACNCAPushParam command");
                        string[] strParts = command.Split(',');
                        int parameter = Convert.ToInt32(strParts.Last());
                        currentSegment.Parameters.Add(parameter);
                        continue;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error in Line {lineNum}: {line} \n {ex.ToString()}");
                }
            }
            return Segments;
        }

        public static string ConvertToUserProgram(List<CNCSegment> segments, int startingId = 1)
        {
            int i = startingId;
            StringBuilder sb = new StringBuilder();
            segments.ForEach(s => sb.AppendLine($"//ID:{startingId++}\n" + s.ToUserProgram() + "\n\n"));
            return sb.ToString();
        }
    }
}
