using Essentium3D.Agito.Domain.Interfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace Essentium3D.AgitoController.Process.Tests
{
    [TestClass()]
    public class PrintProcessTests
    {


        [TestInitialize]
        public void Setup()
        {


        }

        [TestMethod()]
        public void OffTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void ResumeTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void HomingTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void ConnectTest()
        {
            Mock<IRutines> _mock = new Mock<IRutines>();
            _mock.Setup(rutine => rutine.Connect()).Returns(true);

            PrintProcess _process = new PrintProcess(_mock.Object);
            _process.Off();
            _process.Connect();

            Assert.IsTrue(_process.PocessState == States.MainState.CONNECT);
        }

        [TestMethod()]
        public void StartTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void StopTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void HaltTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void AbortTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void PauseTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void CancelTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void TurningOffTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void JogVelocityTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void JogDistanceTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void HozzleTempTest()
        {
            Assert.Fail();
        }
    }
}