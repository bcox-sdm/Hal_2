using Bogus;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Hse240.Test.Attributes;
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
    [RealmDBCleanUpAttribute]
    public class PrintServiceTest
    {
        private readonly Realm _dbContext;
        private readonly Mock<ObserversList> _mockObserversList;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly Mock<IRepository<LastExecutedStatus>> _mockRepository;
        private readonly Mock<IHse240Peripherals> _mockPeripherals;
        private readonly Mock<IWorkflowFlags> _mockWorkflowFlags;
        private readonly Mock<IHse240> _mockHse240;
        private readonly string _filePath;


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

            Mock<IObserver<Essentium3D.Internal.Domain.Model.StatusUpdate>> mockObservable = new Mock<IObserver<Internal.Domain.Model.StatusUpdate>>();
            _mockObserversList.Setup(S => S.GetObserver<Essentium3D.Internal.Domain.Model.StatusUpdate>()).Returns(mockObservable.Object);

            Mock<IObserver<Essentium3D.Internal.Domain.Model.PrintStatus>> mockObservablePrintStatus = new Mock<IObserver<Internal.Domain.Model.PrintStatus>>();
            _mockObserversList.Setup(S => S.GetObserver<Essentium3D.Internal.Domain.Model.PrintStatus>()).Returns(mockObservablePrintStatus.Object);

            _stateMachine = SMHse240.Create();
            _mockRepository = new Mock<IRepository<LastExecutedStatus>>();
            _mockPeripherals = new Mock<IHse240Peripherals>();
            _mockWorkflowFlags = new Mock<IWorkflowFlags>();
            _mockHse240 = new Mock<IHse240>();

            MockToolHeadProperty();

            _filePath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "Assets\\Bracket_v1_160C_120min.gcode";

        }

        private void MockToolHeadProperty() {
            var faker = new Faker("en");
            Mock<IToolhead> mock = new Mock<IToolhead>();
            Mock<IExtruder> mockExtruder = new Mock<IExtruder>();
            mock.SetupGet(s => s.Offsets).Returns( new double[]{ faker.Random.Double(), faker.Random.Double() , faker.Random.Double() });

            mock.SetupGet(s => s.Extruder).Returns(mockExtruder.Object);

            _mockHse240.SetupGet(s => s.ToolHeads).Returns(new List<IToolhead>() { mock.Object, mock.Object });

        }


        private void GoToStandByState() {
            _stateMachine.Fire(MainTrigger.INITIALIZED);
            _stateMachine.Fire(MainTrigger.CONNECT);
            _stateMachine.Fire(MainTrigger.ENABLE_HV);
            _stateMachine.Fire(MainTrigger.COMMUTATE);
            _stateMachine.Fire(MainTrigger.HOME);
            _stateMachine.Fire(MainTrigger.GO_TO_STANDBY);
        }

        [Theory]
        [InlineData(50, 15)]
        [InlineData(70, 30)]
        [InlineData(110, 60)]
        [InlineData(130, 90)]
        [InlineData(300, 120)]
        public void PreHeat_CalculateMissingMinutes_ShouldReturnFullTime(double TargetTemperature, int ExpectedResult)
        {
            //Arrange 

            PrintService obj;

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            PreHeatRanges preHeatRange = _dbContext.All<PreHeatRanges>().ToList().FirstOrDefault(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature);

            //Act 
            var remaining = obj.PreHeat_CalculateMissingMinutes(preHeatRange.PreHeatTime, preHeatRange.OpenDoorMultiplier, DateTimeOffset.Now, 0, 0);

            //Assert
            remaining.Should().Be(ExpectedResult);

        }


        [Theory]
        [InlineData(50, 15, 15)]
        [InlineData(70, 30, 30)]
        [InlineData(110, 60, 60)]
        [InlineData(130, 90, 90)]
        [InlineData(300, 120, 120)]
        public void PreHeat_CalculateMissingMinutes_ShouldReturnFullTimeWhenMaxOpenDoorTime(double TargetTemperature, int OpenDoorTime, int ExpectedResult)
        {
            //Arrange 

            PrintService obj;

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);
            PreHeatRanges preHeatRange = _dbContext.All<PreHeatRanges>().ToList().FirstOrDefault(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature);

            //Act 
            var remaining = obj.PreHeat_CalculateMissingMinutes(preHeatRange.PreHeatTime, preHeatRange.OpenDoorMultiplier, DateTimeOffset.Now.AddMinutes(-1 * ExpectedResult), 0, OpenDoorTime);

            //Assert
            remaining.Should().Be(ExpectedResult);

        }


        [Theory]
        [InlineData(50, 2, 4, 15)]
        [InlineData(70, 2, 6, 30)]
        [InlineData(110, 2, 8, 60)]
        [InlineData(130, 2, 9, 90)]
        [InlineData(300, 2, 10, 120)]
        public void PreHeat_CalculateMissingMinutes_ShouldReturnOpenDoorMultiplier(double TargetTemperature, int OpenDoorTime, int ExpectedResult, int fullTime)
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
        [InlineData(50, 0, 2, 10, 3)]
        [InlineData(70, 0, 3, 12, 15)]
        [InlineData(110, 0, 6, 30, 24)]
        [InlineData(130, 0, 1, 50, 39)]
        [InlineData(300, 0, 32, 60, 28)]
        [InlineData(50, 7, 15, 10, 3)]
        [InlineData(70, 15, 30, 12, 15)]
        [InlineData(110, 10, 46, 30, 24)]
        [InlineData(130, 12, 55, 50, 39)]
        [InlineData(300, 9, 77, 60, 28)]
        public void PreHeat_CalculateMissingMinutes_ShouldReturnAddPreviousElapsedTime(double TargetTemperature, int OpenDoorTime, int ExpectedResult, int time, int PreviousElapsedTime)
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

        [Fact]
        public async Task StartPrinting_WrongFilePath_ShouldTriggerException70101()
        {
            //Arrange 

            PrintService obj;

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            Func<Task> act = async () => await obj.StartPrinting(_filePath + "11");



            //Act 
            (await act.Should().ThrowAsync<EssentiumHSE240Exception>()).Which.ErrorCode.Should().Be(70101);

            //Assert


        }

        [Fact]
        public async Task StartPrinting_BadStateOnMachine_ShouldTriggerException70001()
        {
            //Arrange 

            PrintService obj;

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            Func<Task> act = async () => await obj.StartPrinting(_filePath);



            //Act 
            (await act.Should().ThrowAsync<EssentiumHSE240Exception>()).Which.ErrorCode.Should().Be(70001);

            //Assert
        }

        [Fact]
        public async Task StartPrinting_NotHomePreviously_ShouldTriggerException70102()
        {
            //Arrange 

            PrintService obj;
            GoToStandByState();
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(false);

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            Func<Task> act = async () => await obj.StartPrinting(_filePath);



            //Act 
            (await act.Should().ThrowAsync<EssentiumHSE240Exception>()).Which.ErrorCode.Should().Be(70102);

            //Assert
        }

        [Fact]
        public async Task StartPrinting_NotCalibratePreviously_ShouldTriggerException70103()
        {
            //Arrange 

            PrintService obj;
            GoToStandByState();
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(true);
            _mockWorkflowFlags.SetupGet(s => s.IsCalibrated).Returns(false);

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            Func<Task> act = async () => await obj.StartPrinting(_filePath);



            //Act 
            (await act.Should().ThrowAsync<EssentiumHSE240Exception>()).Which.ErrorCode.Should().Be(70103);

            //Assert
        }


        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ProcessSegmentsAndContinuePrinting_segmentsRemain_WillUpdatedRegardingFillBuffer(bool RemainingSegment)
        {
            //Arrange 

            PrintService obj;
            GoToStandByState();
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(true);
            _mockWorkflowFlags.SetupGet(s => s.IsCalibrated).Returns(false);

            _mockHse240.Setup(s => s.FillBuffer(It.IsAny<int>())).Returns(RemainingSegment);
            _mockHse240.SetupGet(s=>s.CncSettings).Returns( new Hse.Settings.CncSettingsCommon() { PrintLoopPeriod=1 } );

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            bool segmentsRemain = true;
            //Act 
            obj.ProcessSegmentsAndContinuePrinting(ref segmentsRemain);

            //Assert
            segmentsRemain.Should().Be(RemainingSegment);
            
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ProcessSegmentsAndContinuePrinting_segmentsRemain_WillCallFillBufferOnlyOnRemainingSegmentTrue(bool RemainingSegment)
        {
            //Arrange 

            PrintService obj;
            GoToStandByState();
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(true);
            _mockWorkflowFlags.SetupGet(s => s.IsCalibrated).Returns(false);

            _mockHse240.Setup(s => s.FillBuffer(It.IsAny<int>())).Returns(RemainingSegment);
            _mockHse240.SetupGet(s => s.CncSettings).Returns(new Hse.Settings.CncSettingsCommon() { PrintLoopPeriod = 1 });

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            bool segmentsRemain = RemainingSegment;
            //Act 
            obj.ProcessSegmentsAndContinuePrinting(ref segmentsRemain);

            //Assert
            _mockHse240.Verify(s => s.FillBuffer(It.IsAny<int>()), Times.Exactly(!RemainingSegment ? 0 : 1));

        }

        [Fact]
        public async Task ProcessSegmentsAndContinuePrinting_Result_WillRetunrFalseONIsAborted()
        {
            //Arrange 

            PrintService obj;
            GoToStandByState();
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(true);
            _mockWorkflowFlags.SetupGet(s => s.IsCalibrated).Returns(false);

            _mockHse240.Setup(s => s.FillBuffer(It.IsAny<int>())).Returns(false);
            _mockHse240.SetupGet(s => s.CncSettings).Returns(new Hse.Settings.CncSettingsCommon() { PrintLoopPeriod = 1 });
            _mockHse240.SetupGet(s => s.IsAborted).Returns(true);

            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            bool segmentsRemain = false;
            //Act 
            bool result = obj.ProcessSegmentsAndContinuePrinting(ref segmentsRemain);

            //Assert
            result.Should().BeFalse();

        }


        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ProcessSegmentsAndContinuePrinting_Result_WillRetunrIsPrintingValue(bool isPrinting)
        {
            //Arrange 

            PrintService obj;
            GoToStandByState();
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(true);
            _mockWorkflowFlags.SetupGet(s => s.IsCalibrated).Returns(false);

            _mockHse240.Setup(s => s.FillBuffer(It.IsAny<int>())).Returns(false);
            _mockHse240.SetupGet(s => s.CncSettings).Returns(new Hse.Settings.CncSettingsCommon() { PrintLoopPeriod = 1 });
            _mockHse240.SetupGet(s => s.IsAborted).Returns(false);
            _mockHse240.SetupGet(s => s.IsPrinting).Returns(isPrinting);


            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            bool segmentsRemain = false;
            //Act 
            bool result = obj.ProcessSegmentsAndContinuePrinting(ref segmentsRemain);

            //Assert
            result.Should().Be(isPrinting);

        }

        [Theory]
        [InlineData(2)]
        [InlineData(5)]
        [InlineData(10)]

        public async Task WaitUnitlPrintEnd_WillCallXTimesProcessSegmentsAndContinuePrinting(int ExecTimes)
        {
            //Arrange 

            PrintService obj;
            GoToStandByState();
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(true);
            _mockWorkflowFlags.SetupGet(s => s.IsCalibrated).Returns(false);

            _mockHse240.Setup(s => s.FillBuffer(It.IsAny<int>())).Returns(true);
            _mockHse240.SetupGet(s => s.CncSettings).Returns(new Hse.Settings.CncSettingsCommon() { PrintLoopPeriod = 1 });
            _mockHse240.SetupGet(s => s.IsAborted).Returns(false);
            int count = 0; 

            _mockHse240.SetupGet(s => s.IsPrinting).Returns(() => {
                count++;
                if (count >= ExecTimes)
                    return false;
                return true; 
            } );


            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            bool segmentsRemain = true;
            //Act 
            await obj.WaitUnitlPrintEnd();

            //Assert
            _mockHse240.Verify(s => s.FillBuffer(It.IsAny<int>()), Times.Exactly(ExecTimes));

        }

        [Theory]
        [InlineData(2)]
        [InlineData(5)]
        [InlineData(10)]

        public async Task StartPrintingRoutine_WillCall2TimesResetLatchedErrors(int ExecTimes)
        {
            //Arrange 

            PrintService obj;
            GoToStandByState();
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(true);
            _mockWorkflowFlags.SetupGet(s => s.IsCalibrated).Returns(false);

            _mockHse240.Setup(s => s.FillBuffer(It.IsAny<int>())).Returns(true);

            _mockHse240.Setup(s => s.ResetLatchedErrors());
            _mockHse240.SetupGet(s => s.CncSettings).Returns(new Hse.Settings.CncSettingsCommon() { PrintLoopPeriod = 1 });
            _mockHse240.SetupGet(s => s.IsAborted).Returns(false);
            int count = 0;

            _mockHse240.SetupGet(s => s.IsPrinting).Returns(() => {
                count++;
                if (count <= ExecTimes)
                    return false;
                return true;
            });


            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            bool segmentsRemain = true;
            //Act 
            await obj.StartPrintingRoutine();

            //Assert
            _mockHse240.Verify(s => s.ResetLatchedErrors(), Times.Exactly(2));

        }

        [Fact]
        public async Task StartPrinting_WillCallStartCNC()
        {
            //Arrange 

            PrintService obj;
            GoToStandByState();
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(true);
            _mockWorkflowFlags.SetupGet(s => s.IsCalibrated).Returns(true);

            _mockHse240.Setup(s => s.FillBuffer(It.IsAny<int>())).Returns(true);

            
            _mockHse240.Setup(s => s.ResetLatchedErrors());
            _mockHse240.Setup(s => s.StartCNC());
            _mockHse240.SetupGet(s => s.CncSettings).Returns(new Hse.Settings.CncSettingsCommon() { PrintLoopPeriod = 1 });
            _mockHse240.SetupGet(s => s.IsAborted).Returns(false);
            
            int count = 0;

            _mockHse240.SetupGet(s => s.IsPrinting).Returns(() => {
                count++;
                if (count <= 2 || count>=7)
                    return false;
                return true;
            });


            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            bool segmentsRemain = true;
            //Act 
            await obj.StartPrinting(_filePath);

            //Assert
            _mockHse240.Verify(s => s.StartCNC(), Times.Exactly(1));
            _stateMachine.State.Should().Be(MainState.STANDBY);

        }


        [Fact]
        public async Task StartPrinting_WontCallStartCNCBecauseIsAlreadyPrinting()
        {
            //Arrange 

            
            PrintService obj;
            GoToStandByState();
            _stateMachine.Fire(MainTrigger.PRINT);
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(true);
            _mockWorkflowFlags.SetupGet(s => s.IsCalibrated).Returns(true);

            _mockHse240.Setup(s => s.FillBuffer(It.IsAny<int>())).Returns(true);


            _mockHse240.Setup(s => s.ResetLatchedErrors());
            _mockHse240.Setup(s => s.StartCNC());
            _mockHse240.SetupGet(s => s.CncSettings).Returns(new Hse.Settings.CncSettingsCommon() { PrintLoopPeriod = 1 });
            _mockHse240.SetupGet(s => s.IsAborted).Returns(false);

            int count = 0;

            _mockHse240.SetupGet(s => s.IsPrinting).Returns(() => {
                count++;
                if (count <= 2 || count >= 7)
                    return false;
                return true;
            });


            var repository = new GenericRepository<PreHeatRanges>(_dbContext);
            obj = new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object);

            bool segmentsRemain = true;
            //Act 
            await obj.StartPrinting(_filePath);

            //Assert
            _mockHse240.Verify(s => s.StartCNC(), Times.Exactly(0));
            //The main execution process is the one to change the status this only sleep to keep the connection open and the stream to the observer running
            _stateMachine.State.Should().Be(MainState.PRINTING);
        }


    }
}
