using Essentium3D.AgitoController.Process;
using System;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.AgitoController.States;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace Essentium3D.AgitoController.Process.Tests
{
    [TestClass()]
    public class PrintProcessTests
    {
        internal Mock<IRoutines> GetMock()
        {
            var mock = new Mock<IRoutines>();
            mock.Setup(routine => routine.Connect()).Returns(true);
            mock.Setup(routine => routine.PermitPark()).Returns(false);
            mock.Setup(routine => routine.PermitABL()).Returns(false);
            mock.Setup(routine => routine.PermitRunning()).Returns(false);
            mock.Setup(routine => routine.IsHoming).Returns(false);
            mock.Setup(routine => routine.IsPrinting).Returns(false);
            mock.Setup(routine => routine.IsJogging).Returns(false);
            mock.Setup(routine => routine.IsParking).Returns(false);
            return mock;
        }

        [TestMethod()]
        public void GraphTest()
        {
            Mock<IRoutines> _mock = GetMock();
            PrintProcess _process = new PrintProcess(_mock.Object);
            string graph = _process.UmlGraph;
            Console.Write(graph);
            IsTrue(graph.Length > 0);
        }

        [TestInitialize]
        public void Setup()
        {

        }

        [TestMethod()]
        public void OffTest()
        {
            Fail();
        }

        [TestMethod()]
        public void ResumeTest()
        {
            Fail();
        }

        [TestMethod()]
        public void HomingTest()
        {
            Fail();
        }

        [TestMethod()]
        public void ConnectTest()
        {
            Mock<IRoutines> _mock = new Mock<IRoutines>();
            _mock.Setup(routine => routine.Connect()).Returns(true);

            PrintProcess _process = new PrintProcess(_mock.Object);
            _process.Connect();

            IsTrue(_process.CurrentState == States.MainState.CONNECTING);
        }

        [TestMethod()]
        public void StartTest()
        {
            Fail();
        }

        [TestMethod()]
        public void StopTest()
        {
            Fail();
        }

        [TestMethod()]
        public void HaltTest()
        {
            Fail();
        }

        [TestMethod()]
        public void AbortTest()
        {
            Fail();
        }

        [TestMethod()]
        public void PauseTest()
        {
            Fail();
        }

        [TestMethod()]
        public void CancelTest()
        {
            Fail();
        }

        [TestMethod()]
        public void TurningOffTest()
        {
            Fail();
        }

        [TestMethod()]
        public void JogVelocityTest()
        {
            Fail();
        }

        [TestMethod()]
        public void JogDistanceTest()
        {
            Fail();
        }

        [TestMethod()]
        public void HozzleTempTest()
        {
            Fail();
        }

        [TestMethod()]
        public void RoutineHaltTest()
        {
            var mock = GetMock();
            PrintProcess process = new PrintProcess(mock.Object);
            process.Connect();
            while (process.CurrentState == MainState.CONNECTING)
            {
            }
            AreEqual(MainState.READY, process.CurrentState);
            process.XJogVelocity(Directions.POSITIVE);
            AreEqual(MainState.JOGGING_VEL, process.CurrentState);
            process.Halt();
            AreEqual(MainState.READY, process.CurrentState);

        }

        [TestMethod()]
        public void NonCriticalErrorTest()
        {
            var mock = GetMock();
            PrintProcess process = new PrintProcess(mock.Object);
            process.Connect();
            while (process.CurrentState == MainState.CONNECTING)
            {
            }
            AreEqual(MainState.READY, process.CurrentState);
            process.XJogVelocity(Directions.POSITIVE);
            AreEqual(MainState.JOGGING_VEL, process.CurrentState);
            process.NonCriticalError();
            AreEqual(MainState.READY, process.CurrentState);
        }


        [TestMethod()]
        public void CriticalErrorTest()
        {
            var mock = GetMock();
            PrintProcess process = new PrintProcess(mock.Object);
            process.Connect();
            while (process.CurrentState == MainState.CONNECTING)
            {
            }
            AreEqual(MainState.READY, process.CurrentState);
            process.XJogVelocity(Directions.POSITIVE);
            AreEqual(MainState.JOGGING_VEL, process.CurrentState);
            process.CriticalError();
            AreEqual(MainState.RECOVER, process.CurrentState);

        }
    }
}