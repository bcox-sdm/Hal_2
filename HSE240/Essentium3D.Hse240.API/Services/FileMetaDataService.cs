using Essentium3D.Domain.Enums;
using Essentium3D.Gnode;
using Essentium3D.Hse240.API.gRPC;
using Essentium3D.Hse240.API.Services.MetaData;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using static Essentium3D.Hse240.API.gRPC.FileMetaDataService;

namespace Essentium3D.Hse240.API.Services
{
    public class FileMetaDataService : FileMetaDataServiceBase
    {
        private GnodeFactory? gnodeFactory;

        public FileMetaDataService( GnodeFactory gnodeFactory)
        {
            this.gnodeFactory = gnodeFactory;
        }

        public override async Task<Empty> GenerateFileData(FileDataRequest request, ServerCallContext context)
        {
            await GenerateFileData(request.Path);
            return new Empty();
        }

        private void SaveData(string directory, string fileName)
        {
            string filePath = $"{directory}{Path.GetFileNameWithoutExtension(fileName)}";
            string pointsPath = $"{filePath}_Points.json";
            string colorsPath = $"{filePath}_Colors.json";
            string metaPath = $"{filePath}_Meta.json";

            string path = $"{directory}{fileName}";
            var plotData = GetGCodeData(path);
            SaveDataFiles(plotData, pointsPath, colorsPath, metaPath);
        }

        public PlotData? GetGCodeData(string gCodePath)
        {
            var plotData = new PlotData();
            Gnode.Gnode previousGnode = null;
            Gnode.Gnode gnode = null;
            double estPrintTime = 0;
            double maxX = 0;
            double maxY = 0;
            double maxZ = 0;


            using (StreamReader sr = new StreamReader(gCodePath))
            {
                while (sr.Peek() >= 0)
                {
                    var command = sr.ReadLine();

                    if (!string.IsNullOrEmpty(command))
                    {
                        if (gnodeFactory == null) { return null; }

                        gnode = gnodeFactory.CreateGnode(command);

                        //Calculate the corner velocity
                        if (previousGnode != null && gnode.IsMove)
                        {
                            Utilities.SetCornerVelocity(previousGnode, gnode, VendorType.AGITO);
                            estPrintTime += previousGnode.GetTime();
                        }

                        previousGnode = gnode;
                        //TO DO: Add average time for t0 and t1
                        //TO DO: Add average time for g1 e only
                        //TO DO: Add average time heating nozzle and chamber
                        //TO DO: Add average time for wipe and park

                        if (gnode.Arguments.Count == 0)
                        {
                            continue;
                        }

                        if (gnode.IsPrintMove)
                        {

                            var unitRGB = new double[3];

                            if (gnode.Machine.ActiveTool == 0)
                            {

                                //Blue
                                unitRGB[0] = 0;
                                unitRGB[1] = 0.467;
                                unitRGB[2] = 0.937;
                            }
                            else
                            {
                                //Green
                                unitRGB[0] = 0;
                                unitRGB[1] = 0.867;
                                unitRGB[2] = 0.435;
                            }


                            //Add Colors for start and end lines
                            for (int i = 0; i < 2; i++)
                            {
                                plotData.Colors.Add(unitRGB[0]);
                                plotData.Colors.Add(unitRGB[1]);
                                plotData.Colors.Add(unitRGB[2]);

                                double startX = 0;
                                double startY = 0;
                                double startZ = 0;
                                double endX = 0;
                                double endY = 0;
                                double endZ = 0;

                                if (i == 0)
                                {
                                    //Start point of line

                                    startX = gnode.Machine.StartPosition[0];
                                    startY = gnode.Machine.StartPosition[1];
                                    startZ = gnode.Machine.StartPosition[2];
                                    plotData.Points.Add(startX);
                                    plotData.Points.Add(startY);
                                    plotData.Points.Add(startZ);

                                }
                                else
                                {
                                    //End point of the line
                                    endX = gnode.Machine.EndPosition[0];
                                    endY = gnode.Machine.EndPosition[1];
                                    endZ = gnode.Machine.EndPosition[2];
                                    plotData.Points.Add(endX);
                                    plotData.Points.Add(endY);
                                    plotData.Points.Add(endZ);

                                }

                                //Set max X
                                if (startX > maxX)
                                {
                                    maxX = startX;
                                }

                                if (endX > maxX)
                                {
                                    maxX = endX;
                                }


                                //Set max Y
                                if (startY > maxY)
                                {
                                    maxY = startY;
                                }

                                if (endY > maxY)
                                {
                                    maxY = endY;
                                }


                                //Set max Z
                                if (startY > maxY)
                                {
                                    maxY = startY;
                                }

                                if (endZ > maxZ)
                                {
                                    maxZ = endZ;
                                }
                            }

                        }
                    }
                }


            }

            plotData.EstimatedPrintTime = estPrintTime;

            if (gnode != null && gnode.IsMove)
            {
                plotData.EstimatedPrintTime += Math.Round(gnode.GetTime(), 2);

            }

            var camera = new Camera();
            camera.X = maxX * 0.87;
            camera.Y = maxY * 0.81;

            if (maxZ < 10)
            {
                camera.Z = camera.Y;
            }
            else
            {
                camera.Z = maxZ * 4.37;

            }

            plotData.Camera = camera;


            return plotData;
        }


        private void SaveDataFiles(PlotData? plotData, string pointsPath, string colorsPath, string metaDataPath)
        {
            if (plotData == null) { return; }

            string colorsJSON = Newtonsoft.Json.JsonConvert.SerializeObject(plotData.Colors);
            string pointsJSON = Newtonsoft.Json.JsonConvert.SerializeObject(plotData.Points);

            var metaData = new PlotMetaData()
            {
                Camera = plotData.Camera,
                EstimatedPrintTime = plotData.EstimatedPrintTime
            };


            string metaJSON = Newtonsoft.Json.JsonConvert.SerializeObject(metaData);

            using (StreamWriter sw = File.CreateText(pointsPath))
            {
                sw.WriteLine(pointsJSON);
            }

            using (StreamWriter sw = File.CreateText(colorsPath))
            {
                sw.WriteLine(colorsJSON);
            }

            using (StreamWriter sw = File.CreateText(metaDataPath))
            {
                sw.WriteLine(metaJSON);
            }
        }

        public async Task GenerateFileData(string path)
        {
            if (!File.Exists(path))
            {
                return;
            }

            FileInfo fi = new FileInfo(path);

            if (fi.Directory != null)
            {
                var directory = $"{fi.Directory.FullName}\\";
                string dataPath = $"{directory}{Path.GetFileNameWithoutExtension(fi.Name)}.json";

                //Only generate if file does not exist
                if (File.Exists(dataPath))
                {
                    return;
                }

                SaveData(directory, fi.Name);
            }

            await Task.CompletedTask;
        }
       
    }
}
