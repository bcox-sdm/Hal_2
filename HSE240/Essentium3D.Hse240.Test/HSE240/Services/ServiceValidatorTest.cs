using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Repository;
using FluentAssertions;
using Moq;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.HSE240.Services
{
    public class ServiceValidatorTest
    {

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 
            ServiceValidator obj ;
            var stateMachine= new StateMachine<MainState, MainTrigger>(MainState.INITIALIZING);
            var mockRepository =  new Mock<IRepository<LastExecutedStatus>>();

            //Act 
            obj = new ServiceValidator(stateMachine, mockRepository.Object);

            //Assert
            obj.Should().NotBeNull();

        }

        [Fact]
        public void ShouldCanTriggerStateReturnTrue()
        {
            //Arrange 
            ServiceValidator obj;
            var stateMachine = new StateMachine<MainState, MainTrigger>(MainState.INITIALIZING);
            stateMachine.Configure(MainState.INITIALIZING)
                .Permit(MainTrigger.INITIALIZED, MainState.DISCONNECTED);
            var mockRepository = new Mock<IRepository<LastExecutedStatus>>();
            obj = new ServiceValidator(stateMachine, mockRepository.Object);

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
            var stateMachine = new StateMachine<MainState, MainTrigger>(MainState.INITIALIZING);
            stateMachine.Configure(MainState.INITIALIZING)
                .Permit(MainTrigger.INITIALIZED, MainState.DISCONNECTED);
            var mockRepository = new Mock<IRepository<LastExecutedStatus>>();
            obj = new ServiceValidator(stateMachine, mockRepository.Object);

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
            var stateMachine = new StateMachine<MainState, MainTrigger>(MainState.INITIALIZING);
            stateMachine.Configure(MainState.INITIALIZING)
                .Permit(MainTrigger.INITIALIZED, MainState.DISCONNECTED);
            var mockRepository = new Mock<IRepository<LastExecutedStatus>>();
            mockRepository.Setup(S => S.DeleteAll());
            mockRepository.Setup(S => S.Add(It.IsAny<LastExecutedStatus>()));


            obj = new ServiceValidator(stateMachine, mockRepository.Object);

            //Act 
             obj.TriggerState(MainTrigger.INITIALIZED);

            //Assert
            mockRepository.Verify(M=>M.DeleteAll(), Times.Once());
            mockRepository.Verify(M => M.Add(It.IsAny<LastExecutedStatus>()), Times.Once());

        }
    }
}
