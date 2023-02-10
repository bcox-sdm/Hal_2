using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.Settings;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model.PrinterStatus;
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
    public class PrinterStartupServiceTest
    {

        private readonly Mock<IRepository<LastExecutedStatus>> _mockRepository;
        private readonly Mock<IProductBase> _mockProductBase;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly Mock<IObserver<StatusUpdate>>  _mockObserver ;
        public PrinterStartupServiceTest() {
            _mockRepository= new Mock<IRepository<LastExecutedStatus>>();
            _mockProductBase = new Mock<IProductBase>();
            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.DISCONNECTED);
            _mockObserver = new Mock<IObserver<StatusUpdate>>();
        }

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 

            //Act 
            var obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockProductBase.Object, _mockObserver.Object);

            //Assert
            obj.Should().NotBeNull();

        }


        [Fact]
        public void Connect_ShouldCallConnectonIPrinterStartupService()
        {
            //Arrange 
            PrinterStartupService obj;

            _stateMachine.Configure(MainState.DISCONNECTED)
                .Permit(MainTrigger.CONNECT, MainState.STAND_BY);

            _mockProductBase.Setup(S => S.Connect());

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockProductBase.Object, _mockObserver.Object);

            //Act 
            obj.Connect();

            //Assert

            _mockProductBase.Verify(S => S.Connect(), Times.Once());
            _stateMachine.State.Should().Be(MainState.STAND_BY);
        }


        [Fact]
        public void Connect_ShouldRiseErrorWrongStateIPrinterStartupService()
        {
            //Arrange 
            PrinterStartupService obj;
                      

            _mockProductBase.Setup(S => S.Connect());

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockProductBase.Object, _mockObserver.Object);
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
            _stateMachine.Configure(MainState.DISCONNECTED)
              .Permit(MainTrigger.CONNECT, MainState.STAND_BY);

            _stateMachine.Configure(MainState.STAND_BY)
                 .Permit(MainTrigger.CONNECT_ERROR, MainState.DISCONNECTED);

            _mockProductBase.Setup(S => S.Connect()).Callback(()=> throw new Exception("Test Error"));

            obj = new PrinterStartupService(_stateMachine, _mockRepository.Object, _mockProductBase.Object, _mockObserver.Object);
            Action act = () => obj.Connect();



            //Act 
            act.Should().Throw<EssentiumException>().WithMessage("Unknown Error");

            //Assert
            _stateMachine.State.Should().Be(MainState.DISCONNECTED);
        }
    }
}
