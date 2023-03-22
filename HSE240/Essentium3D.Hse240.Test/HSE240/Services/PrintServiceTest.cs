using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Repository;
using FluentAssertions;
using Moq;
using Realms;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Test.HSE240.Services
{
    public class PrintServiceTest
    {
        private readonly Realm _dbContext;
        private readonly Mock<ObserversList> _mockObserversList;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly Mock<IRepository<LastExecutedStatus>> _mockRepository;
        private readonly Mock<IHse240Peripherals> _mockPeripherals;
        private readonly Mock<IWorkflowFlags> _mockWorkflowFlags;
        private readonly Mock<IHse240> _mockHse240;
        
        public PrintServiceTest() {
            var config = new InMemoryConfiguration(Guid.NewGuid().ToString());
            _dbContext = Realm.GetInstance(config);
            _dbContext.Write(() => { 
            _dbContext.Add<PreHeatRanges>(new PreHeatRanges { MinTemperature = 0, MaxTemperature = 60, PreHeatTime = 15, OpenDoorMultiplier = 1 });
            _dbContext.Add<PreHeatRanges>(new PreHeatRanges { MinTemperature = 61, MaxTemperature = 100, PreHeatTime = 30, OpenDoorMultiplier = 2 });
            _dbContext.Add<PreHeatRanges>(new PreHeatRanges { MinTemperature = 101, MaxTemperature = 120, PreHeatTime = 60, OpenDoorMultiplier = 3 });
            _dbContext.Add<PreHeatRanges>(new PreHeatRanges { MinTemperature = 121, MaxTemperature = 150, PreHeatTime = 90, OpenDoorMultiplier = 3.5 });
            _dbContext.Add<PreHeatRanges>(new PreHeatRanges { MinTemperature = 151, MaxTemperature = 9999999, PreHeatTime = 120, OpenDoorMultiplier = 4 });
            });

            _mockObserversList = new Mock<ObserversList>();
            _stateMachine = SMHse240.Create();
            _mockRepository = new Mock<IRepository<LastExecutedStatus>>();
            _mockPeripherals = new Mock<IHse240Peripherals>();
            _mockWorkflowFlags = new Mock<IWorkflowFlags>();
            _mockHse240 = new Mock<IHse240>();
        }


        [Theory]
        [InlineData(50, 15)]
        [InlineData(70, 30)]
        [InlineData(110, 60)]
        [InlineData(130, 90)]
        [InlineData(300, 120)]
        public void PreHeat_CalculateMissingMinutes_ShouldReturnFullTime(double TargetTemperature , int ExpectedResult)
        {
            //Arrange 

            PrintService obj;
          
            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);
        
            PreHeatRanges preHeatRange = _dbContext.All<PreHeatRanges>().ToList().FirstOrDefault(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature);

            //Act 
            var remaining = obj.PreHeat_CalculateMissingMinutes(preHeatRange.PreHeatTime,preHeatRange.OpenDoorMultiplier, DateTimeOffset.Now, 0, 0);

            //Assert
            remaining.Should().Be(ExpectedResult);

        }


        [Theory]
        [InlineData(50,15, 15)]
        [InlineData(70,30, 30)]
        [InlineData(110,60, 60)]
        [InlineData(130,90, 90)]
        [InlineData(300,120, 120)]
        public void PreHeat_CalculateMissingMinutes_ShouldReturnFullTimeWhenMaxOpenDoorTime(double TargetTemperature, int OpenDoorTime, int ExpectedResult)
        {
            //Arrange 

            PrintService obj;

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);
            PreHeatRanges preHeatRange = _dbContext.All<PreHeatRanges>().ToList().FirstOrDefault(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature);

            //Act 
            var remaining = obj.PreHeat_CalculateMissingMinutes(preHeatRange.PreHeatTime, preHeatRange.OpenDoorMultiplier, DateTimeOffset.Now.AddMinutes(-1* ExpectedResult), 0, OpenDoorTime);

            //Assert
            remaining.Should().Be(ExpectedResult);

        }


        [Theory]
        [InlineData(50, 2, 4,15)]
        [InlineData(70, 2, 6,30)]
        [InlineData(110,2, 8,60)]
        [InlineData(130, 2, 9,90)]
        [InlineData(300, 2, 10,120)]
        public void PreHeat_CalculateMissingMinutes_ShouldReturnOpenDoorMultiplier(double TargetTemperature, int OpenDoorTime, int ExpectedResult,int fullTime)
        {
            //Arrange 

            PrintService obj;

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);
            PreHeatRanges preHeatRange = _dbContext.All<PreHeatRanges>().ToList().FirstOrDefault(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature);

            //Act 
            var remaining = obj.PreHeat_CalculateMissingMinutes(preHeatRange.PreHeatTime, preHeatRange.OpenDoorMultiplier, DateTimeOffset.Now.AddMinutes(-1 * fullTime).AddSeconds(1), 0, OpenDoorTime);

            //Assert
            remaining.Should().Be(ExpectedResult);

        }


        [Theory]
        [InlineData(50, 0, 2, 10,3)]
        [InlineData(70, 0, 3, 12,15)]
        [InlineData(110, 0, 6, 30,24)]
        [InlineData(130, 0, 1, 50,39)]
        [InlineData(300, 0, 32, 60,28)]
        [InlineData(50, 7, 15, 10, 3)]
        [InlineData(70, 15 , 30, 12, 15)]
        [InlineData(110, 10, 46, 30, 24)]
        [InlineData(130, 12, 55, 50, 39)]
        [InlineData(300, 9, 77, 60, 28)]
        public void PreHeat_CalculateMissingMinutes_ShouldReturnAddPreviousElapsedTime(double TargetTemperature, int OpenDoorTime, int ExpectedResult, int time,int PreviousElapsedTime)
        {
            //Arrange 

            PrintService obj;

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);
            PreHeatRanges preHeatRange = _dbContext.All<PreHeatRanges>().ToList().FirstOrDefault(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature);

            //Act 
            var remaining = obj.PreHeat_CalculateMissingMinutes(preHeatRange.PreHeatTime, preHeatRange.OpenDoorMultiplier, DateTimeOffset.Now.AddMinutes(-1 * time).AddSeconds(1), PreviousElapsedTime, OpenDoorTime);

            //Assert
            remaining.Should().Be(ExpectedResult);

        }

      
    }
}
