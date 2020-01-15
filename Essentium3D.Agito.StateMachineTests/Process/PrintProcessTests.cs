using System;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace Essentium3D.AgitoController.Process.Tests
{
    [TestClass()]
    public class PrintProcessTests
    {
        [TestMethod()]
        public void GraphTest()
        {
            Mock<IRoutines> _mock = new Mock<IRoutines>();
            _mock.Setup(rutine => rutine.Connect()).Returns(true);

            PrintProcess _process = new PrintProcess(_mock.Object);
            string graph = _process.UmlGraph;
            Console.Write(graph);
            Assert.IsTrue(graph.Length>0);
        }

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
            Mock<IRoutines> _mock = new Mock<IRoutines>();
            _mock.Setup(rutine => rutine.Connect()).Returns(true);

            PrintProcess _process = new PrintProcess(_mock.Object);
            _process.Connect();

            Assert.IsTrue(_process.CurrentState == States.MainState.CONNECTING);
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

        [TestMethod()]
        public void RoutineHaltTest()
        {
            Mock<IRoutines> _mock = new Mock<IRoutines>();
            _mock.Setup(rutine => rutine.Connect()).Returns(true);

            PrintProcess _process = new PrintProcess(_mock.Object);
            _process.Connect();
            while(_process.CurrentState == MainState.CONNECTING)
            Assert.AreEqual(MainState.READY, _process.CurrentState);
            //_process.Homing(); //StartHome
            //_process.Halt();


        }
    }
}