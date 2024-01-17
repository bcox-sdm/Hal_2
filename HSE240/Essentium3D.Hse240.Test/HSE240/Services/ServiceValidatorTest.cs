
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Hse240.Test.Attributes;
using Essentium3D.Internal.Domain.Enums;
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
using System.Reactive.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.HSE240.Services
{
    [RealmDBCleanUpAttribute]
    public class ServiceValidatorTest
    {
        private PrinterDBContext _dbContext;
        private readonly Mock<ObserversList> _mockObserversList;
       private string connectionString = $"DataSource={Guid.NewGuid().ToString()};mode=memory;cache=shared";
        private SqliteConnection keepAliveConnection;
        public ServiceValidatorTest() {
            keepAliveConnection = new SqliteConnection(connectionString);
            keepAliveConnection.Open();
            _mockObserversList = new Mock<ObserversList>();
        }

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 
            ServiceValidator obj ;
            var stateMachine= new StateMachineIsolated();
            var mockRepository =  new Mock<IRepository<LastExecutedStatus>>();
            var mockObserver = new Mock<IObserver<StatusUpdate>>();

            //Act 
            obj = new ServiceValidator(stateMachine, mockRepository.Object, _mockObserversList.Object);

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public void ShouldCanTriggerStateReturnTrue()
        {
            //Arrange 
            ServiceValidator obj;
            var stateMachine = new StateMachineIsolated();
            var mockObserver = new Mock<IObserver<StatusUpdate>>();
            stateMachine.StateMachine = new StateMachine<MainState, MainTrigger>(MainState.INITIALIZING);
            stateMachine.StateMachine.Configure(MainState.INITIALIZING)
                .Permit(MainTrigger.INITIALIZED, MainState.DISCONNECTED);
            var mockRepository = new Mock<IRepository<LastExecutedStatus>>();
            obj = new ServiceValidator(stateMachine, mockRepository.Object, _mockObserversList.Object);

            //Act 
            var result = obj.CanTriggerState(MainTrigger.INITIALIZED);

            //Assert
            result.Should().BeTrue();

        }


        [Fact]
        public void ShouldCanTriggerStateReturnFalse()
        {
            //Arrange 
            ServiceValidator obj;
            var mockObserver = new Mock<IObserver<StatusUpdate>>();
            var stateMachine = new StateMachineIsolated();
            stateMachine.StateMachine=  new StateMachine<MainState, MainTrigger>(MainState.INITIALIZING);
            stateMachine.StateMachine.Configure(MainState.INITIALIZING)
                .Permit(MainTrigger.INITIALIZED, MainState.DISCONNECTED);
            var mockRepository = new Mock<IRepository<LastExecutedStatus>>();
            obj = new ServiceValidator(stateMachine, mockRepository.Object, _mockObserversList.Object);

            //Act 
            var result = obj.CanTriggerState(MainTrigger.JOG);

            //Assert
            result.Should().BeFalse();

        }

        [Fact]
        public void ShouldCallRepositoryAddOnTriggerState()
        {
            //Arrange 
            ServiceValidator obj;

            Mock<IObserver<Essentium3D.Internal.Domain.Model.StatusUpdate>> mockObservable = new Mock<IObserver<Internal.Domain.Model.StatusUpdate>>();
            _mockObserversList.Setup(S => S.GetObserver<Essentium3D.Internal.Domain.Model.StatusUpdate>()).Returns(mockObservable.Object);

            var mockObserver = new Mock<IObserver<StatusUpdate>>();
            var stateMachine = new StateMachineIsolated();
            stateMachine.StateMachine = new StateMachine<MainState, MainTrigger>(MainState.INITIALIZING);
            stateMachine.StateMachine.Configure(MainState.INITIALIZING)
                .Permit(MainTrigger.INITIALIZED, MainState.DISCONNECTED);
            var mockRepository = new Mock<IRepository<LastExecutedStatus>>();
            mockRepository.Setup(S => S.DeleteAll());
            mockRepository.Setup(S => S.Add(It.IsAny<LastExecutedStatus>()));


            obj = new ServiceValidator(stateMachine, mockRepository.Object, _mockObserversList.Object);

            //Act 
             obj.TriggerState(MainTrigger.INITIALIZED);

            //Assert
            mockRepository.Verify(M=>M.DeleteAll(), Times.Once());
            mockRepository.Verify(M => M.Add(It.IsAny<LastExecutedStatus>()), Times.Once());

        }


       

        [Fact]
        public void ShouldGetLastStoredStateReturnINITIALIZING()
        {
            //Arrange 
            _dbContext = new PrinterDBContext(connectionString);
            _dbContext.Database.EnsureCreated();
            ServiceValidator obj;
            var mockObserver = new Mock<IObserver<StatusUpdate>>();
            var stateMachine = new StateMachineIsolated();
            stateMachine.StateMachine = new StateMachine<MainState, MainTrigger>(MainState.INITIALIZING);
            stateMachine.StateMachine.Configure(MainState.INITIALIZING)
                .Permit(MainTrigger.INITIALIZED, MainState.DISCONNECTED);
            var repository = new GenericRepository<LastExecutedStatus>(_dbContext);
            obj = new ServiceValidator(stateMachine, repository, _mockObserversList.Object);

            //Act 
            var state=obj.GetLastStoredState();

            //Assert
            state.Should().Be(MainState.INITIALIZING);

        }


        [Fact]
        public void ShouldGetLastStoredStateReturnDISCONNECTED()
        {
            //Arrange 
            Mock<IObserver<Essentium3D.Internal.Domain.Model.StatusUpdate>> mockObservable = new Mock<IObserver<Internal.Domain.Model.StatusUpdate>>();
            _mockObserversList.Setup(S => S.GetObserver<Essentium3D.Internal.Domain.Model.StatusUpdate>()).Returns(mockObservable.Object);
            _dbContext = new PrinterDBContext(connectionString);
            _dbContext.Database.EnsureCreated();
            ServiceValidator obj;
            var mockObserver = new Mock<IObserver<StatusUpdate>>();
            var stateMachine = new StateMachineIsolated();
            stateMachine.StateMachine = new StateMachine<MainState, MainTrigger>(MainState.INITIALIZING);
            stateMachine.StateMachine.Configure(MainState.INITIALIZING)
                .Permit(MainTrigger.INITIALIZED, MainState.DISCONNECTED);
            var repository = new GenericRepository<LastExecutedStatus>(_dbContext);
            obj = new ServiceValidator(stateMachine, repository, _mockObserversList.Object);
            obj.TriggerState(MainTrigger.INITIALIZED);

            //Act 
            var state = obj.GetLastStoredState();

            //Assert
            state.Should().Be(MainState.DISCONNECTED);

        }
    }
}
