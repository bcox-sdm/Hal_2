using NUnit.Framework;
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
    }
}