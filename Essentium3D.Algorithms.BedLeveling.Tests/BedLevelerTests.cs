using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Essentium3D.Algorithms.BedLeveling.Tests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void ThreePointBedLevel_OffsetOnly()
        {
            var bedLeveler =  new BedLeveler();
            Vector3 p1 = new Vector3(50, 50, 10);
            Vector3 p2 = new Vector3(250, 100, 10);
            Vector3 p3 = new Vector3(450, 50, 10);

            double[] results = bedLeveler.ThreePointBedLevel(p1, p2, p3);
            Assert.IsTrue((-10 - results[0]) < double.Epsilon);
            Assert.IsTrue(results[1] <  double.Epsilon);
            Assert.IsTrue(results[2] < double.Epsilon);
        }

        [Test]
        public void ThreePointBedLevel_AllOffsets()
        {
            var bedLeveler = new BedLeveler();
            Vector3 p1 = new Vector3(65, 40, -0.267f);
            Vector3 p2 = new Vector3(380, 455, -0.312f);
            Vector3 p3 = new Vector3(695, 40, 1.213f);

            double[] results = bedLeveler.ThreePointBedLevel(p1, p2, p3);
            double expected = 0.25;
            Assert.IsTrue((expected - results[0]) < double.Epsilon, $"Expected:{expected} But Was:{results[0]}");
            expected = -0.78;
            Assert.IsTrue((expected - results[1]) < double.Epsilon, $"Expected:{expected} But Was:{results[0]}");
            expected = 2.58;
            Assert.IsTrue((expected - results[2]) < double.Epsilon, $"Expected:{expected} But Was:{results[0]}");

        }

        [Test]
        public void NPoint_Test()
        {
            var bedLeveler = new BedLeveler();
            //Vector3 z1CrntsV = new Vector3(0, 0, 0);
            //Vector3 z2CrntsV = new Vector3(719.2f, 902.3f, 0);
            //Vector3 z3CrntsV = new Vector3(1438.5f, 0, 0);
            //Vector3 zOCrntsV = new Vector3(280.9f, 59.1f, 0);
            Vector3 z1CrntsV = new Vector3(0, 0, 0);
            Vector3 z2CrntsV = new Vector3(65, 65, 0);
            Vector3 z3CrntsV = new Vector3(130, 0, 0);
            Vector3 zOCrntsV = new Vector3(3, 0, 0);

            List<Vector3> screwCrdnts = new List<Vector3>();
            screwCrdnts.Add(z1CrntsV);
            screwCrdnts.Add(z2CrntsV);
            screwCrdnts.Add(z3CrntsV);
            screwCrdnts.Add(zOCrntsV);

            Vector3 p1V = new Vector3(3, 0, 0);
            Vector3 p2V = new Vector3(3, 0, -2);
            Vector3 p3V = new Vector3(6, 0, -1);
            Vector3 p4V = new Vector3(6, 0, -3);
            Vector3 p5V = new Vector3(9, 0, -2);
            Vector3 p6V = new Vector3(9, 0, -4);
            Vector3 p7V = new Vector3(3, 10, 0);
            Vector3 p8V = new Vector3(3, 10, -2);
            Vector3 p9V = new Vector3(6, 10, -1);
            Vector3 p10V = new Vector3(6, 10, -3);
            Vector3 p11V = new Vector3(9, 10, -2);
            Vector3 p12V = new Vector3(9, 10, -4);

            List<Vector3> points = new List<Vector3>();
            points.Add(p1V);
            points.Add(p2V);
            points.Add(p3V);
            points.Add(p4V);
            points.Add(p5V);
            points.Add(p6V);
            points.Add(p7V);
            points.Add(p8V);
            points.Add(p9V);
            points.Add(p10V);
            points.Add(p11V);
            points.Add(p12V);


            double[] zOffsets = bedLeveler.NPointBedLevel(points, screwCrdnts);

            double delta = .001;
            double check = Math.Abs(zOffsets[0] - (.999));

            Assert.IsTrue(Math.Abs(zOffsets[0] - (.999999)) < delta);
            Assert.IsTrue(Math.Abs(zOffsets[1] - (-21.666666)) < delta);
            Assert.IsTrue(Math.Abs(zOffsets[2] - (-43.333333)) < delta);          
        }
    }
}