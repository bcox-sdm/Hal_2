using System;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL;
using Essentium3D.AgitoController.States;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;

namespace Essentium3D.Agito.StateMachine.Process.Tests
{
    [TestClass()]
    public class PrintProcessTests
    {
        internal Mock<IProduct> GetMock()
        {
            var mock = new Mock<IProduct>();
            mock.Setup(product => product.Connect());
            mock.Setup(product => product.PermitPark()).Returns(false);
            mock.Setup(product => product.PermitABL()).Returns(false);
            mock.Setup(product => product.PermitRunning()).Returns(false);
            mock.Setup(product => product.IsHoming).Returns(false);
            mock.Setup(product => product.IsPrinting).Returns(false);
            mock.Setup(product => product.IsMoving).Returns(false);
            return mock;
        }

        [TestMethod()]
        public void GraphTest()
        {
            Mock<IProduct> _mock = GetMock();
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
            Mock<IProduct> _mock = new Mock<IProduct>();
            _mock.Setup(product => product.Connect());

            PrintProcess _process = new PrintProcess(_mock.Object);
            _process.Connect();

            IsTrue(_process.CurrentState == MainState.CONNECTING);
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
        public void productHaltTest()
        {
            var mock = GetMock();
            PrintProcess process = new PrintProcess(mock.Object);
            process.Connect();
            while (process.CurrentState == MainState.CONNECTING)
            {
            }
            AreEqual(MainState.READY, process.CurrentState);
            process.Jog(HSE_AxisID.X0, JogType.VELOCITY, Directions.POSITIVE);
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
            process.Jog(HSE_AxisID.X0, JogType.VELOCITY, Directions.POSITIVE);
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
            process.Jog(HSE_AxisID.X0, JogType.VELOCITY,Directions.POSITIVE);
            AreEqual(MainState.JOGGING_VEL, process.CurrentState);
            process.CriticalError();
            AreEqual(MainState.RECOVER, process.CurrentState);

        }
    }
}