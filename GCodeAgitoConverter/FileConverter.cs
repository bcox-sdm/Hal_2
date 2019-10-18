//#define ENABLE_GNODES
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Essentium
{

    namespace Converter
    {
        public class FileConverter : object
        {
            public List<Gnode> Gnodes = new List<Gnode>();
            public List<CNCASegment> Segments = new List<CNCASegment>();
            public CNCASegment CurrentSegment;

            public FileConverter()
            {
                
            }
            public FileConverter(string path)
            {
                /// Takes .Gcode/.nc/.UserParam and convert it to Gnodes/Segments
                ///
                string fileExtension = Path.GetExtension(path);
                Console.WriteLine($"File Extension: {fileExtension}");
                switch (fileExtension)
                {
                    case "nc":
                        _ConvertFromNC(path);
                        break;
                    case "gcode":
                        _ConvertFromNC(path);
                        break;
                    case ".txt":
                        _ConvertFromUserParam(path);
                        break;
                    default:
                        Segments = default(List<CNCASegment>);
                        throw new FileLoadException("File Extension not Compatible");
                }
                CurrentSegment = Segments.First();
            }

            private void _ConvertFromUserParam(string path)
            {
                string[] lines = File.ReadAllLines(path);
                foreach (string line in lines)
                {
                    if (line.StartsWith("//"))
                        continue;
                    if (line.StartsWith("ACNCAPushType"))
                    {
                        string[] strParts = line.Split(',');
                        int type = Convert.ToInt32(strParts.Last());
                        CNCASegment newSegment = new CNCASegment(type);
                        Segments.Add(newSegment);
                        CurrentSegment = Segments.Last();
                        continue;
                    }
                    if (line.StartsWith("ACNCAPushParam"))
                    {
                        string[] strParts = line.Split(',');
                        int parameter = Convert.ToInt32(strParts.Last());
                        CurrentSegment.AddParameter(parameter);
                        continue;
                    }
                }
                CurrentSegment = Segments.First();
            }

            private void _ConvertFromNC(string path)
            {
                Constants.Corner corner =  new Constants.Corner();
                FormatConverter converter = new FormatConverter();
                string[] lines = File.ReadAllLines(path);
                foreach (string line in lines)
                {
                    if (line.StartsWith(";"))
                        continue;
                    Gnode gnode  = converter.ConvertToGnodesFromString(line);
                    if (gnode.code != -1)
                        Gnodes.Add(gnode);
                }
                Segments = converter.ConvertGnodesToSegments(Gnodes, corner);
                CurrentSegment = Segments.First();
            }






        }
    }
}