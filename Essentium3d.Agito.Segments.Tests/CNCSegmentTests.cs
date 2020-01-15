using Essentium3d.Agito.Segments;
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;

namespace Essentium3d.Agito.Segments.Tests
{
    [TestClass]
    public class CNCSegmentTests
    {
        public CNCSegmentTests()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region Additional test attributes
        //
        // You can use the following additional attributes as you write your tests:
        //
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Use TestInitialize to run code before running each test 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void ConstructorsTests()
        {
            //Only Type no Axes
            CNCSegment segmentTest = new CNCSegment(SegmentType.T10_RelativeAbsolute);
            Assert.AreEqual(SegmentType.T10_RelativeAbsolute, segmentTest.Type);
            Assert.AreEqual(0,segmentTest.InvolvedAxes.Count);
            int encryptedTypeTest = (int)0xAFFFFFF;
            Assert.AreEqual(encryptedTypeTest, segmentTest.EncryptedType, $"Expected: {encryptedTypeTest:X}, Actual: {segmentTest.EncryptedType:X}");

            // Segment Type and Axes

            var involvedAxes = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B, CNCAxisId.C };
            segmentTest = new CNCSegment(SegmentType.T1_LinearMotion, involvedAxes);
            Assert.AreEqual(SegmentType.T1_LinearMotion, segmentTest.Type);
            Assert.AreEqual(involvedAxes, segmentTest.InvolvedAxes);
            encryptedTypeTest = (int)0x1012FFF;
            Assert.AreEqual(encryptedTypeTest, segmentTest.EncryptedType, $"Expected: {encryptedTypeTest:X}, Actual: {segmentTest.EncryptedType:X}");

            List<int> parameters = new List<int> { 1000, 0 };
            involvedAxes = new List<CNCAxisId>() {CNCAxisId.A, CNCAxisId.B};
            segmentTest = new CNCSegment(SegmentType.T13_SetPositions, parameters, involvedAxes);
            Assert.AreEqual(SegmentType.T13_SetPositions, segmentTest.Type);
            Assert.AreEqual(involvedAxes, segmentTest.InvolvedAxes);
            Assert.AreEqual(parameters, segmentTest.Parameters);
            encryptedTypeTest = (int)0xD01FFFF;
            Assert.AreEqual(encryptedTypeTest, segmentTest.EncryptedType, $"Expected: {encryptedTypeTest:X}, Actual: {segmentTest.EncryptedType:X}");

            // Segment encrypted Types
            encryptedTypeTest = (int)0xF12FFFF;
            parameters = new List<int>();
            segmentTest = new CNCSegment(encryptedTypeTest);
            Assert.AreEqual(SegmentType.T15_SetMaximalVelocityJumpParams, segmentTest.Type);
            Assert.IsTrue(segmentTest.InvolvedAxes.Contains(CNCAxisId.B));
            Assert.IsTrue(segmentTest.InvolvedAxes.Contains(CNCAxisId.C));
            Assert.AreEqual(0, segmentTest.Parameters.Count);
            Assert.AreEqual(encryptedTypeTest, segmentTest.EncryptedType, $"Expected: {encryptedTypeTest:X}, Actual: {segmentTest.EncryptedType:X}");

            // Segment encrypted Types
            encryptedTypeTest = (int)0x1201FFFF;
            parameters = new List<int>() { 1000, 2000 };
            segmentTest = new CNCSegment(encryptedTypeTest, parameters);
            Assert.AreEqual(SegmentType.T18_MultipleWriteToUserArrayAndWait, segmentTest.Type);
            Assert.IsTrue(segmentTest.InvolvedAxes.Contains(CNCAxisId.A));
            Assert.IsTrue(segmentTest.InvolvedAxes.Contains(CNCAxisId.B));
            Assert.AreEqual(2, segmentTest.Parameters.Count);
            Assert.AreEqual(parameters, segmentTest.Parameters);
            Assert.AreEqual(encryptedTypeTest, segmentTest.EncryptedType, $"Expected: {encryptedTypeTest:X}, Actual: {segmentTest.EncryptedType:X}");

            // Segment encrypted Types
            encryptedTypeTest = (int)0x12FFFFF;//19922943;
            parameters = new List<int>() { 270, 2999, 0 };
            segmentTest = new CNCSegment(encryptedTypeTest, parameters);
            Assert.AreEqual(SegmentType.T1_LinearMotion, segmentTest.Type);
            Assert.IsTrue(segmentTest.InvolvedAxes.Contains(CNCAxisId.C));
            Assert.AreEqual(3, segmentTest.Parameters.Count);
            Assert.AreEqual(parameters, segmentTest.Parameters);
            Assert.AreEqual(encryptedTypeTest, segmentTest.EncryptedType, $"Expected: {encryptedTypeTest:X}, Actual: {segmentTest.EncryptedType:X}");
            Utils.ValidateSegment(segmentTest);

        }

        [TestMethod]
        public void GetInvolvedAxesTest()
        {
            int encryptedTypeTest = (int)0x00012345;
            List<CNCAxisId> result = Utils.GetInvolvedAxes(encryptedTypeTest);
            Assert.IsTrue(result.Contains(CNCAxisId.A));
            Assert.IsTrue(result.Contains(CNCAxisId.B));
            Assert.IsTrue(result.Contains(CNCAxisId.C));
            Assert.IsTrue(result.Contains(CNCAxisId.D));
            Assert.IsTrue(result.Contains(CNCAxisId.E));
            Assert.IsTrue(result.Contains(CNCAxisId.F));

            encryptedTypeTest = (int)0x00012FFF;
            result = Utils.GetInvolvedAxes(encryptedTypeTest);
            Assert.IsTrue(result.Contains(CNCAxisId.A));
            Assert.IsTrue(result.Contains(CNCAxisId.B));
            Assert.IsTrue(result.Contains(CNCAxisId.C));

            encryptedTypeTest = (int)0x000FFFFF;
            result = Utils.GetInvolvedAxes(encryptedTypeTest);
            Assert.IsTrue(result.Contains(CNCAxisId.A));

            encryptedTypeTest = (int)0x001FFFFF;
            result = Utils.GetInvolvedAxes(encryptedTypeTest);
            Assert.IsTrue(result.Contains(CNCAxisId.B));

            encryptedTypeTest = (int)0x002FFFFF;
            result = Utils.GetInvolvedAxes(encryptedTypeTest);
            Assert.IsTrue(result.Contains(CNCAxisId.C));

        }


        [TestMethod]
        public void CalculateEncryptedType()
        {

            // Push Vector Params.
            int expected = (int)0x05FFFFFF;
            CNCSegment result = new CNCSegment(SegmentType.T5_SetVectorParams);
            Assert.AreEqual(expected, result.EncryptedType, $"Expected: {expected:X}, Actual: {result.EncryptedType:X}");

            // Push Linear motion, involved: A, B
            expected = (int)0x0701FFFF;
            var involvedAxes = new List<CNCAxisId>() { CNCAxisId.A, CNCAxisId.B };
            result = new CNCSegment(SegmentType.T7_SetInitialPositions, involvedAxes);
            Assert.AreEqual(expected, result.EncryptedType, $"Expected: {expected:X}, Actual: {result.EncryptedType:X}");
        }

    }
}
