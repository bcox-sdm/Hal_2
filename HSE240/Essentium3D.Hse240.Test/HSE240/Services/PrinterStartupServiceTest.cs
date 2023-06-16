using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.Settings;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Hse240.Test.Attributes;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Context;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Repository;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Moq;
using Realms;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.HSE240.Services
{
    [RealmDBCleanUpAttribute]
    public class PrinterStartupServiceTest
    {

        private readonly Mock<IRepository<LastExecutedStatus>> _mockRepository;
        private readonly Mock<IHse240> _mockProductBase;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly Mock<IObserver<StatusUpdate>> _mockObserver;
        private readonly Mock<IWorkflowFlags> _mockWorkflowFlags;
        private readonly Mock<ObserversList> _mockObserversList;

        private PrinterDBContext _dbContext;
       private string connectionString = $"DataSource={Guid.NewGuid().ToString()};mode=memory;cache=shared";
        private SqliteConnection keepAliveConnection;

        public PrinterStartupServiceTest()
        {
            keepAliveConnection = new SqliteConnection(connectionString);
            keepAliveConnection.Open();

        

            _mockRepository = new Mock<IRepository<LastExecutedStatus>>();
            _mockProductBase = new Mock<IHse240>();
            _stateMachine =  SMHse240.Create();
            _mockObserver = new Mock<IObserver<StatusUpdate>>();
            _mockWorkflowFlags = new Mock<IWorkflowFlags>();
            _mockObserversList = new Mock<ObserversList>();
            Mock<IObserver<Essentium3D.Internal.Domain.Model.StatusUpdate>> mockObservable = new Mock<IObserver<Internal.Domain.Model.StatusUpdate>>();
            _mockObserversList.Setup(S => S.GetObserver<Essentium3D.Internal.Domain.Model.StatusUpdate>()).Returns(mockObservable.Object);
            _stateMachine.Fire(MainTrigger.INITIALIZED);
        }

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 

            //Act 
            var obj = new PrinterStartupService(_stateMachine, _mockRepository.Object , _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);

            //Assert
            obj.Should().NotBeNull();
        }


        [Fact]
        public void Connect_ShouldCallConnectonIPrinterStartupService()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll()).Returns(true);
            _mockProductBase.Setup(S => S.EnableHighVoltage()).Returns(true);
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE )).Returns(true);
            _mockProductBase.SetupGet(s => s.IsConnected).Returns(true);
            _mockProductBase.SetupGet(s => s.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);
            

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);

            //Act 
            obj.Connect();

            //Assert

            _mockProductBase.Verify(S => S.Connect(), Times.Once());
            _mockProductBase.Verify(S => S.EnableHighVoltage(), Times.Once());
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Once());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Once());
            _stateMachine.State.Should().Be(MainState.STANDBY);
        }


        [Fact]
        public void Connect_ShouldRiseErrorWrongStateIPrinterStartupService()
        {
            //Arrange 
            PrinterStartupService obj;
            _stateMachine.Fire(MainTrigger.CONNECT);
            _mockProductBase.SetupGet(s => s.IsConnected).Returns(true);

            _mockProductBase.Setup(S => S.Connect());

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.Connect();



            //Act 
            act.Should().Throw<Exception>().WithMessage("Invalid action for the current state");

            //Assert
        }


        [Fact]
        public void Connect_ShouldRiseErrorUnkowErrorService()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect()).Callback(() => throw new Exception("Test Error"));

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.Connect();



            //Act 
            act.Should().Throw<EssentiumException>().WithMessage("Unknown Error");

            //Assert
            _stateMachine.State.Should().Be(MainState.DISCONNECTED);
        }

        [Fact]
        public async void ConnectwithLastStatePrinting_ShouldRiseError70002()
        {
            //Arrange 
            PrinterStartupService obj;
            _dbContext = new PrinterDBContext(connectionString);
            _dbContext.Database.EnsureCreated();

            var repository = new GenericRepository<LastExecutedStatus>(_dbContext);

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.SetupGet(s => s.IsConnected).Returns(true);

            repository.Add(new LastExecutedStatus { 
                        ExceutionTime = DateTimeOffset.Now,
                        LastStatus = (int) MainState.PRINTING
            }); ;

            obj = new PrinterStartupService(_stateMachine, repository, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.Connect();



            //Act 
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70002);

            //Assert
            _stateMachine.State.Should().Be(MainState.CONNECTING);
        }

        [Fact]
        public async void ConnectwithIsPrintDisconnected_ShouldRiseError70002()
        {
            //Arrange 
            PrinterStartupService obj;
        
            _mockProductBase.Setup(S => S.Connect());
            _mockWorkflowFlags.Setup(S=>S.IsPrintDisconnected).Returns(true);
            _mockProductBase.SetupGet(s => s.IsConnected).Returns(true);


            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.Connect();



            //Act 
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70002);

            //Assert
            _stateMachine.State.Should().Be(MainState.CONNECTING);
        }

        [Fact]
        public async void ConnectError_ShouldRiseError70000()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.SetupGet(s => s.IsConnected).Returns(false);

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.Connect();

            //Act 
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70000);

            //Assert
            _stateMachine.State.Should().Be(MainState.DISCONNECTED);
        }




        [Fact]
        public void ContinueConnecting_ShouldCallControllerMethods()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll()).Returns(true);
            _mockProductBase.Setup(S => S.EnableHighVoltage()).Returns(true);
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE)).Returns(true);
            _mockProductBase.SetupGet(s => s.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);

            _stateMachine.Fire(MainTrigger.CONNECT);

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);

            //Act 
            obj.ContinueConnecting();

            //Assert

            
            _mockProductBase.Verify(S => S.EnableHighVoltage(), Times.Once());
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Once());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Once());
            _stateMachine.State.Should().Be(MainState.STANDBY);
        }

        [Fact]
        public void ContinueConnecting_ShouldSetFalseIsPrintDisconnected()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll()).Returns(true);
            _mockProductBase.Setup(S => S.EnableHighVoltage()).Returns(true);
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE)).Returns(true);
            _mockProductBase.SetupGet(s => s.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);

            _stateMachine.Fire(MainTrigger.CONNECT);

            bool value = true;
            _mockWorkflowFlags.SetupSet(S => S.IsPrintDisconnected).Callback(b=> value=b);
            _mockWorkflowFlags.SetupGet(S => S.IsPrintDisconnected).Returns(()=> value);
            var workflags = _mockWorkflowFlags.Object;
            workflags.IsPrintDisconnected= true;
            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, workflags, _mockProductBase.Object);

            //Act 
            obj.ContinueConnecting();

            //Assert
            workflags.IsPrintDisconnected.Should().BeFalse();


        }

        [Fact]
        public void ContinueConnecting_ShouldRiseErrorWrongStateIPrinterStartupService()
        {
            //Arrange 
            PrinterStartupService obj;
            StateMachineMoveToStateMachineFromINITIALIZING();

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.ContinueConnecting();

            //Act 
            act.Should().Throw<Exception>().WithMessage("Invalid action for the current state");

            //Assert
        }

        [Fact]
        public void EnableHV_ShouldCallControllerMethods()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll()).Returns(true);
            _mockProductBase.Setup(S => S.EnableHighVoltage()).Returns(true);
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE)).Returns(true);
            _mockProductBase.SetupGet(s => s.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);

            _stateMachine.Fire(MainTrigger.CONNECT);

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);

            //Act 
            obj.EnableHV(false);

            //Assert


            _mockProductBase.Verify(S => S.EnableHighVoltage(), Times.Once());
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Once());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Once());
            _stateMachine.State.Should().Be(MainState.STANDBY);
        }

        [Fact]
        public void EnableHV_ShouldRiseErrorWrongStateIPrinterStartupService()
        {
            //Arrange 
            PrinterStartupService obj;
            StateMachineMoveToStateMachineFromINITIALIZING();

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.EnableHV(false);

            //Act 
            act.Should().Throw<Exception>().WithMessage("Invalid action for the current state");

            //Assert
        }

        [Fact]
        public void EnableHV_ShouldCallOnlyEnableAll()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll());
            _mockProductBase.Setup(S => S.EnableHighVoltage()).Returns(true);
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE));
            _mockProductBase.SetupGet(s => s.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);

            _stateMachine.Fire(MainTrigger.CONNECT);

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);

            //Act 
            obj.EnableHV(true);

            //Assert


            _mockProductBase.Verify(S => S.EnableHighVoltage(), Times.Once());
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Never());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Never());
            _stateMachine.State.Should().Be(MainState.STANDBY);
        }


        [Fact]
        public void Commute_ShouldCallControllerMethods()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll()).Returns(true);
            _mockProductBase.Setup(S => S.EnableAll());
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE)).Returns(true);
            _stateMachine.Fire(MainTrigger.CONNECT);
            _stateMachine.Fire(MainTrigger.ENABLE_HV);
            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);

            //Act 
            obj.Commute(false);

            //Assert


            _mockProductBase.Verify(S => S.EnableAll(), Times.Never());
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Once());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Once());
            _stateMachine.State.Should().Be(MainState.STANDBY);
        }

        [Fact]
        public void Commute_ShouldRiseError()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll());
            _mockProductBase.Setup(S => S.EnableAll());
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE)).Returns(false);
            _stateMachine.Fire(MainTrigger.CONNECT);
            _stateMachine.Fire(MainTrigger.ENABLE_HV);
            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.Commute(false);

            //Act 
            act.Should().Throw<Exception>().WithMessage("Commutate fail max try number reached");

            //Assert


            _mockProductBase.Verify(S => S.EnableAll(), Times.Never());
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Once());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Never());
            _stateMachine.State.Should().Be(MainState.COMMUTATING);
        }

        [Fact]
        public void Commute_ShouldRiseErrorWrongStateIPrinterStartupService()
        {
            //Arrange 
            PrinterStartupService obj;
            StateMachineMoveToStateMachineFromINITIALIZING();
            _stateMachine.Fire(MainTrigger.PRINT);
            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.Commute(false);

            //Act 
            act.Should().Throw<Exception>().WithMessage("Invalid action for the current state");

            //Assert
        }

        [Fact]
        public void Commute_ShouldCallOnlyCommutateMainAxes()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll());
            _mockProductBase.Setup(S => S.EnableAll());
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE)).Returns(true);
            _stateMachine.Fire(MainTrigger.CONNECT);
            _stateMachine.Fire(MainTrigger.ENABLE_HV);
            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);

            //Act 
            obj.Commute(true);

            //Assert


            _mockProductBase.Verify(S => S.EnableAll(), Times.Never());
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Once());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Never());
            _stateMachine.State.Should().Be(MainState.STANDBY);
        }

        [Fact]
        public void Home_ShouldCallControllerMethods()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll()).Returns(true);
            _mockProductBase.Setup(S => S.EnableAll());
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE));
            _stateMachine.Fire(MainTrigger.CONNECT);
            _stateMachine.Fire(MainTrigger.ENABLE_HV);
            _stateMachine.Fire(MainTrigger.COMMUTATE);
            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);

            //Act 
            obj.Home();

            //Assert


            _mockProductBase.Verify(S => S.EnableAll(), Times.Never());
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Never());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Once());
            _stateMachine.State.Should().Be(MainState.STANDBY);
        }

        [Fact]
        public void Home_ShouldRiseErrorWrongStateIPrinterStartupService()
        {
            //Arrange 
            PrinterStartupService obj;
            StateMachineMoveToStateMachineFromINITIALIZING();
            _stateMachine.Fire(MainTrigger.PRINT);
            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.Home();

            //Act 
            act.Should().Throw<Exception>().WithMessage("Invalid action for the current state");

            //Assert
        }

        [Fact]
        public void Home_ShouldCallOnlyHome()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll()).Returns(true);
            _mockProductBase.Setup(S => S.EnableAll());
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE));
            _stateMachine.Fire(MainTrigger.CONNECT);
            _stateMachine.Fire(MainTrigger.ENABLE_HV);
            _stateMachine.Fire(MainTrigger.COMMUTATE);

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);

            //Act 
            obj.Home();

            //Assert


            _mockProductBase.Verify(S => S.EnableAll(), Times.Never());
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Never());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Once());
            _stateMachine.State.Should().Be(MainState.STANDBY);
        }

        [Fact]
        public void Home_EnableHV_Commutate_DidntCallControllerMethodsWhenAlreadyDoneBefore()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll());
            _mockProductBase.Setup(S => S.EnableAll());
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE));
            _mockProductBase.SetupGet(s => s.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);

            _stateMachine.Fire(MainTrigger.CONNECT);

            _mockWorkflowFlags.Setup(S=> S.IsCommutated).Returns(true);
            _mockWorkflowFlags.Setup(S => S.IsHomed).Returns(true);
            _mockWorkflowFlags.Setup(S => S.IsHVEnabled).Returns(true);

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);

            //Act 
            obj.ContinueConnecting();

            //Assert


            _mockProductBase.Verify(S => S.EnableAll(), Times.Never());
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Never());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Never());
            _stateMachine.State.Should().Be(MainState.STANDBY);
        }


        [Fact]
        public void Connect_ShouldReturnError80001()
        {
            //Arrange 
            PrinterStartupService obj;

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll());
            _mockProductBase.Setup(S => S.EnableHighVoltage()).Returns(true);
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE)).Returns(false);
            _mockProductBase.SetupGet(s => s.IsConnected).Returns(true);
            _mockProductBase.SetupGet(s => s.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);
            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.Connect();

            //Act 
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(80001);

            //Assert

            _mockProductBase.Verify(S => S.Connect(), Times.Once());
            _mockProductBase.Verify(S => S.EnableHighVoltage(), Times.Once());
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Once());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Never());
            _stateMachine.State.Should().Be(MainState.COMMUTATING);
        }

        [Fact]
        public void Connect_ShouldReturnError80002()
        {
            //Arrange 
            PrinterStartupService obj;

            bool onlyOneTrue = false; 

            _mockProductBase.Setup(S => S.Connect());
            _mockProductBase.Setup(S => S.HomeAll());
            _mockProductBase.Setup(S => S.EnableHighVoltage()).Returns(false);
            _mockProductBase.Setup(s => s.GetAxisFault()).Returns(() => { onlyOneTrue = !onlyOneTrue; return onlyOneTrue; });
            _mockProductBase.Setup(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE)).Returns(false);
            _mockProductBase.SetupGet(s => s.IsConnected).Returns(true);
            _mockProductBase.SetupGet(s => s.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);


            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _mockProductBase.Object);
            Action act = () => obj.Connect();

            //Act 
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(80002);

            //Assert

            _mockProductBase.Verify(S => S.Connect(), Times.Once());
            _mockProductBase.Verify(S => S.EnableHighVoltage(), Times.Exactly(2));
            _mockProductBase.Verify(S => S.CommutateMainAxes(Agito.Domain.ComtMode.JUMP_TO_ZERO_PHASE), Times.Never());
            _mockProductBase.Verify(S => S.HomeAll(), Times.Never());
            _stateMachine.State.Should().Be(MainState.ENABLING);
        }


        private void StateMachineMoveToStateMachineFromINITIALIZING() {
            _stateMachine.Fire(MainTrigger.CONNECT);
            _stateMachine.Fire(MainTrigger.ENABLE_HV);
            _stateMachine.Fire(MainTrigger.COMMUTATE);
            _stateMachine.Fire(MainTrigger.HOME);
            _stateMachine.Fire(MainTrigger.GO_TO_STANDBY);
        }
    }
}

