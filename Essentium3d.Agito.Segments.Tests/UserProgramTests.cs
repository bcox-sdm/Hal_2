using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Essentium3D.Agito.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Essentium3d.Agito.Segments.Tests
{
    [TestClass]
    public class UserProgramTests
    {
        //Clone Test Files from:
        // https://EssentiumHSE@dev.azure.com/EssentiumHSE/Essentium3D.GCodeTestFiles/_git/Essentium3D.GCodeTestFiles
        // Change the path folder to the new folder in App

        private static string UserProgramTestsPath = ConfigurationManager.AppSettings["RootFolder"] + ConfigurationManager.AppSettings["UserProgramsTestPath"];  

        [TestMethod]
        public void SimpleHouseTest()
        {
            var segments =
                UserProgram.ConvertToSegments(UserProgramTestsPath + @"\House\House.UserProg.txt");
            Assert.AreEqual(8, segments.Count);
            Assert.AreEqual(SegmentType.T5_SetVectorParams, segments.First().Type);
        }


        [TestMethod]
        public void SimpleCubeTest()
        {
            var segments =
                UserProgram.ConvertToSegments(UserProgramTestsPath + @"\CubeTest\Cube_NoEOnly.UserProg.txt");
            Assert.AreEqual(36, segments.Count);
            Assert.AreEqual(SegmentType.T5_SetVectorParams, segments.First().Type);
        }


        [TestMethod]
        public void SimpleSquareTest()
        {
            var segments =
                UserProgram.ConvertToSegments(UserProgramTestsPath + @"\SimpleSquare\SimpleSquare.UserProg.txt");
            Assert.AreEqual(40, segments.Count);
            Assert.AreEqual(SegmentType.T5_SetVectorParams, segments.First().Type);
        }
    }
}
