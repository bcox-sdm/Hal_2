using Essentium3D.Agito.Segments;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GnodeToSegments.GNodeCommand;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using Essentium3D.Gnode;

namespace Essentium3D.HAL.Builder.Tests
{
    [TestClass]
    public class GCodeCommandConverterSingleHead
    {
        [TestMethod]
        public void FactoryGTest()
        {
            Dictionary<char, double?> args = new Dictionary<char, double?>();
            Gnode.Gnode node = new Gnode.Gnode ('G', 1,
                                    new MachineState() { },
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter  result = GNodeCommandConverterFactory.Instance.Create(node, product);
            Assert.IsInstanceOfType(result, typeof(GCommand));

        }

        [TestMethod]
        public void FactoryMTest()
        {
            Dictionary<char, double?> args = new Dictionary<char, double?>();
            Gnode.Gnode node = new Gnode.Gnode ('M', 1,
                                    new MachineState() { },
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter  result = GNodeCommandConverterFactory.Instance.Create(node, product);
            Assert.IsInstanceOfType(result, typeof(MCommand));
        }

        [TestMethod]
        public void FactorySTest()
        {
            Dictionary<char, double?> args = new Dictionary<char, double?>();
            Gnode.Gnode node = new Gnode.Gnode ('S', 1,
                                    new MachineState() { },
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter  result = GNodeCommandConverterFactory.Instance.Create(node, product);
            Assert.IsInstanceOfType(result, typeof(SCommand));
        }

        [TestMethod]
        public void FactoryTTest()
        {
            Dictionary<char, double?> args = new Dictionary<char, double?>();
            Gnode.Gnode node = new Gnode.Gnode ('T', 1,
                                    new MachineState() { },
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter  result = GNodeCommandConverterFactory.Instance.Create(node, product);
            Assert.IsInstanceOfType(result, typeof(TCommand));
        }


        [TestMethod]
        public void GCommandParse()
        {
            Dictionary<char, double?> args = new Dictionary<char, double?>();
            Gnode.Gnode node = new Gnode.Gnode ('G', 1,
                                    new MachineState() { },
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter  result = GNodeCommandConverterFactory.Instance.Create(node, product);
            Assert.IsNotNull(result.Parse());

        }


        [TestMethod]
        public void MCommandParse()
        {
            Dictionary<char, double?> args = new Dictionary<char, double?>();
            Gnode.Gnode node = new Gnode.Gnode ('M', 104,
                                    new MachineState() { },
                                    args);
            SingleHeadHSE product = new SingleHeadHSE();
            IGnodeConverter  result = GNodeCommandConverterFactory.Instance.Create(node, product);
            Assert.IsNotNull(result.Parse());

        }


        private void writeSegment(StreamWriter writer, CNCSegment segment) {
            writer.WriteLine("ACNCAPushType," + segment.EncryptedType.ToString());
            if (segment.Parameters != null) {
                foreach (int param in segment.Parameters) {
                    writer.WriteLine("ACNCAPushParam," + param.ToString());
                }
            }
            writer.WriteLine(string.Empty);
        }
        //i know this is not a unit test but is for client test 
        [TestMethod]
        public void GenerateSegmentCode()
        {
            string FileToProcess = "D:/Projects/Essentium3D/GIT/Essentium3D.GCodeTestFiles/GcodeToSegments/Test00- SimpleSquare.nc";
            FileInfo file = new FileInfo(FileToProcess);
            using (StreamWriter testFile = new StreamWriter("C:\\Essentium/"+file.Name+".txt", false))
            {
                SingleHeadHSE product = new SingleHeadHSE();
                GnodeFactory  gnodeFactory = new GnodeFactory ();

                List<CNCSegment> segments = product.InitialConfigurationSegments();
                testFile.WriteLine("//Initial Configuration");

                foreach (CNCSegment segment in segments) {
                    writeSegment(testFile, segment);
                }

                using (StreamReader reader = File.OpenText(FileToProcess))
                {

                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();


                        try
                        {
                            Gnode.Gnode gnode = gnodeFactory.CreateGnode(line);
                            if (gnode.Code != -1)
                            {
                                if (gnode.Command == 'G' && gnode.Code == 1) 
                                { }
                                List<CNCSegment> list = product.ParseGnodeToSegment(gnode);
                                testFile.WriteLine("//Original Line :"+ line);
                                foreach (CNCSegment segment in list)
                                {
                                    writeSegment(testFile, segment);
                                }
                            }
                        }
                        catch (Exception ex)
                        { }
                    }
                }
            }

        }
    }
}
