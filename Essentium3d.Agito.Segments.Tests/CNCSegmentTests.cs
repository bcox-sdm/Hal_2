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
            Assert.AreEqual(InvolvedAxes.None, segmentTest.InvolvedAxes);
            int typeTest = (int)0xAFFFFFF;
            Assert.AreEqual(typeTest, segmentTest.EncryptedType, $"Expected: {typeTest:X}, Actual: {segmentTest.EncryptedType:X}");

            // Segment Type and Axes
            segmentTest = new CNCSegment(SegmentType.T1_LinearMotion, InvolvedAxes.ABC);
            Assert.AreEqual(SegmentType.T1_LinearMotion, segmentTest.Type);
            Assert.AreEqual(InvolvedAxes.ABC, segmentTest.InvolvedAxes);
            typeTest = (int)0x1012FFF;
            Assert.AreEqual(typeTest, segmentTest.EncryptedType, $"Expected: {typeTest:X}, Actual: {segmentTest.EncryptedType:X}");


            List<int> parameters = new List<int> { 1000, 0 };
            segmentTest = new CNCSegment(SegmentType.T13_SetPositions, parameters, InvolvedAxes.AB);
            Assert.AreEqual(SegmentType.T13_SetPositions, segmentTest.Type);
            Assert.AreEqual(InvolvedAxes.AB, segmentTest.InvolvedAxes);
            Assert.AreEqual(parameters, segmentTest.Parameters);
            typeTest = (int)0xD01FFFF;
            Assert.AreEqual(typeTest, segmentTest.EncryptedType, $"Expected: {typeTest:X}, Actual: {segmentTest.EncryptedType:X}");

            // Segment encrypted Types
            typeTest = (int)0xFF12FFF;
            parameters = new List<int>();
            segmentTest = new CNCSegment(typeTest);
            Assert.AreEqual(SegmentType.T15_SetMaximalVelocityJumpParams, segmentTest.Type);
            Assert.AreEqual(InvolvedAxes.BC, segmentTest.InvolvedAxes);
            Assert.AreEqual(0, segmentTest.Parameters.Count);
            Assert.AreEqual(typeTest, segmentTest.EncryptedType, $"Expected: {typeTest:X}, Actual: {segmentTest.EncryptedType:X}");

            // Segment encrypted Types
            typeTest = (int)0x1201FFFF;
            parameters = new List<int>() { 1000, 2000 };
            segmentTest = new CNCSegment(typeTest, parameters);
            Assert.AreEqual(SegmentType.T18_MultipleWriteToUserArrayAndWait, segmentTest.Type);
            Assert.AreEqual(InvolvedAxes.AB, segmentTest.InvolvedAxes);
            Assert.AreEqual(2, segmentTest.Parameters.Count);
            Assert.AreEqual(parameters, segmentTest.Parameters);
            Assert.AreEqual(typeTest, segmentTest.EncryptedType, $"Expected: {typeTest:X}, Actual: {segmentTest.EncryptedType:X}");
        }

        [TestMethod]
        public void GetInvolvedAxesTest()
        {
            int typeTest = (int)0x00012345;
            InvolvedAxes result = Utils.GetInvolvedAxes(typeTest);
            InvolvedAxes expected = InvolvedAxes.ABC | InvolvedAxes.D | InvolvedAxes.EF;
            Assert.AreEqual(expected, result);

            typeTest = (int)0x00012FFF;
            result = Utils.GetInvolvedAxes(typeTest);
            expected = InvolvedAxes.ABC;
            Assert.AreEqual(expected, result);

            typeTest = (int)0x000FFFFF;
            result = Utils.GetInvolvedAxes(typeTest);
            expected = InvolvedAxes.A;
            Assert.AreEqual(expected, result);

            typeTest = (int)0x00F1FFFF;
            result = Utils.GetInvolvedAxes(typeTest);
            expected = InvolvedAxes.B;
            Assert.AreEqual(expected, result);

        }


        [TestMethod]
        public void CalculateEncryptedType()
        {

            // Push Vector Params.
            int test = 100663295;
            CNCSegment result = new CNCSegment(SegmentType.T5_SetVectorParams, InvolvedAxes.None);
            Assert.AreEqual(test, result.EncryptedType, $"Expected: {test:X}, Actual: {result.EncryptedType:X}");


            // Push Set initia; positions, involved: A, B
            test = 117571583;
            result = new CNCSegment(SegmentType.T7_SetInitialPositions, InvolvedAxes.AB);
            Assert.AreEqual(test, result.EncryptedType, $"Expected: {test:X}, Actual: {result.EncryptedType:X}");


            // Push Linear motion, involved: A, B
            test = 16908287;
            result = new CNCSegment(SegmentType.T1_LinearMotion, InvolvedAxes.AB);
            Assert.AreEqual(test, result.EncryptedType, $"Expected: {test:X}, Actual: {result.EncryptedType:X}");
        }

        #region SupportMethods
        [TestMethod]
        public void CountInvolvedAxesTest()
        {
            Assert.AreEqual(1, Utils.CountInvolvedAxes(InvolvedAxes.A));
            Assert.AreEqual(1, Utils.CountInvolvedAxes(InvolvedAxes.B));
            Assert.AreEqual(1, Utils.CountInvolvedAxes(InvolvedAxes.C));
            Assert.AreEqual(2, Utils.CountInvolvedAxes(InvolvedAxes.AB));
            Assert.AreEqual(2, Utils.CountInvolvedAxes(InvolvedAxes.BC));
            Assert.AreEqual(2, Utils.CountInvolvedAxes(InvolvedAxes.AC));
            Assert.AreEqual(3, Utils.CountInvolvedAxes(InvolvedAxes.ABC));
            Assert.AreEqual(2, Utils.CountInvolvedAxes(InvolvedAxes.A | InvolvedAxes.E));
            Assert.AreEqual(2, Utils.CountInvolvedAxes(InvolvedAxes.B | InvolvedAxes.F));
            Assert.AreEqual(2, Utils.CountInvolvedAxes(InvolvedAxes.C | InvolvedAxes.G));
            Assert.AreEqual(2, Utils.CountInvolvedAxes(InvolvedAxes.D | InvolvedAxes.H));
            Assert.AreEqual(6, Utils.CountInvolvedAxes(InvolvedAxes.ABC | InvolvedAxes.EFG));
        }

        #endregion

    }
}
