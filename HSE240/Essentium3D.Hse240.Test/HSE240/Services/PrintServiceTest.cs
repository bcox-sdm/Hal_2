using Bogus;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.StateMachine;
using Essentium3D.Hse240.Test.Attributes;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Service;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.Config;
using Essentium3D.Storage.Context;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using Essentium3D.Storage.Repository;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Interfaces;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Moq;
using Realms;
using Stateless;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DB = Essentium3D.Storage.Model.MaterialManagment;

namespace Essentium3D.Hse240.Test.HSE240.Services
{
    [RealmDBCleanUpAttribute]
    public class PrintServiceTest
    {
        private readonly PrinterDBContext _dbContext;
        private readonly Mock<ObserversList> _mockObserversList;
        private readonly StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly Mock<IRepository<LastExecutedStatus>> _mockRepository;
        private readonly Mock<IHse240Peripherals> _mockPeripherals;
        private readonly Mock<IWorkflowFlags> _mockWorkflowFlags;
        private readonly Mock<IHse240> _mockHse240;
        private readonly string _filePath;
        private readonly GenericRepository<DB.PrinterModel> _RepositoryPrinterModel;
        private readonly Mock<IMaterialManagmentService> _mockMaterialManagmentService;
        private readonly GenericRepository<PreHeatRanges>  repository ;
        private readonly GenericRepository<PrintJob> _RepositorPrintJob;
        private string connectionString = $"DataSource={Guid.NewGuid().ToString()};mode=memory;cache=shared";
        private SqliteConnection keepAliveConnection;
        private readonly OverrideFlows _overrideFlows;
        public PrintServiceTest()
        {
            keepAliveConnection = new SqliteConnection(connectionString);
            keepAliveConnection.Open();

            _dbContext = new PrinterDBContext(connectionString);
            _dbContext.Database.EnsureCreated();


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
            _RepositoryPrinterModel = new GenericRepository<DB.PrinterModel>(_dbContext);
            _mockMaterialManagmentService = new Mock<IMaterialManagmentService>();
            _RepositorPrintJob = new GenericRepository<PrintJob>(_dbContext);
            MockToolHeadProperty();
            _overrideFlows = new OverrideFlows() { EmulationFLows = false };
            repository = new GenericRepository<PreHeatRanges>(_dbContext);
            repository = new GenericRepository<PreHeatRanges>(_dbContext);
            _filePath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "Assets\\Bracket_v1_160C_120min.gcode";

        }

        private PrintService CreateObj() {
            return new PrintService(repository, _mockObserversList.Object, _stateMachine, _mockRepository.Object, _mockPeripherals.Object, _mockWorkflowFlags.Object, _mockHse240.Object, _mockMaterialManagmentService.Object, _RepositoryPrinterModel, _RepositorPrintJob, _overrideFlows, new TokenHandler());
        }

        private void MockToolHeadProperty()
        {
            var faker = new Faker("en");
            Mock<IHsehead> mock = new Mock<IHsehead>();
            Mock<IExtruder> mockExtruder = new Mock<IExtruder>();
            mock.SetupGet(s => s.Offsets).Returns(new double[] { faker.Random.Double(), faker.Random.Double(), faker.Random.Double(), 0 });

            mock.SetupGet(s => s.Extruder).Returns(mockExtruder.Object);

            _mockHse240.SetupGet(s => s.ToolHeads).Returns(new List<IHsehead>() { mock.Object, mock.Object });

        }

        private void GoToStandByState()
        {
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

            obj = CreateObj();

            PreHeatRanges preHeatRange = _dbContext.PreHeatRanges.ToList().FirstOrDefault(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature);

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

            obj = CreateObj();
            PreHeatRanges preHeatRange = _dbContext.PreHeatRanges.ToList().FirstOrDefault(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature);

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

            obj = CreateObj();
            PreHeatRanges preHeatRange = _dbContext.PreHeatRanges.ToList().FirstOrDefault(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature);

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

            obj = CreateObj();
            PreHeatRanges preHeatRange = _dbContext.PreHeatRanges.ToList().FirstOrDefault(R => R.MinTemperature <= TargetTemperature && TargetTemperature <= R.MaxTemperature);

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

            obj = CreateObj();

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

            obj = CreateObj();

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

            obj = CreateObj();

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

            obj = CreateObj();

            Func<Task> act = async () => await obj.StartPrinting(_filePath);



            //Act 
            (await act.Should().ThrowAsync<EssentiumHSE240Exception>()).Which.ErrorCode.Should().Be(70103);

            //Assert
        }


        [Theory(Skip = "Now this functions is not incharge of the printing")]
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
            _mockHse240.SetupGet(s => s.CncSettings).Returns(new Hse.Settings.CncSettingsCommon() { PrintLoopPeriod = 1 });

            obj = CreateObj();

            bool segmentsRemain = true;
            //Act 
            obj.ProcessSegments();

            //Assert
            segmentsRemain.Should().Be(RemainingSegment);

        }

        [Theory(Skip = "Now this functions is not incharge of the printing")]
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

            obj = CreateObj();

            bool segmentsRemain = RemainingSegment;
            //Act 
            obj.ProcessSegments();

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

            obj = CreateObj();

            bool segmentsRemain = false;
            //Act 
            bool result = obj.ProcessSegments();

            //Assert
            result.Should().BeFalse();

        }


        [Theory(Skip = "Now this functions is not incharge of the printing")]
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
            _mockHse240.SetupGet(s => s.IsPaused).Returns(false);
            _mockHse240.SetupGet(s => s.IsCnCRunning).Returns(isPrinting);


            obj = CreateObj();

            bool segmentsRemain = false;
            //Act 
            bool result = obj.ProcessSegments();
           
            //Assert
            result.Should().Be(isPrinting);

        }

        [Theory(Skip = "Now this functions is not incharge of the printing")]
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

            _mockHse240.SetupGet(s => s.IsCnCRunning).Returns(() =>
            {
                count++;
                if (count >= ExecTimes)
                    return false;
                return true;
            });


            obj = CreateObj();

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

            _mockHse240.SetupGet(s => s.IsCnCRunning).Returns(() =>
            {
                count++;
                if (count <= ExecTimes)
                    return false;
                return true;
            });


            obj = CreateObj();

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
            _mockHse240.Setup(s => s.ValidateCanistersReadyToPrint(It.IsAny<List<int>>())).Returns(true);
            var mockToolHead = new Mock<IHsehead>();
            var mockHeater = new Mock<IHeater>();
            var mockExtruder = new Mock<IExtruder>();
            mockToolHead.SetupGet(s => s.Heater).Returns(mockHeater.Object);
            mockToolHead.SetupGet(s => s.Extruder).Returns(mockExtruder.Object);


            var _status = new Mock<IDigitalInput>();
            _status.Setup(s => s.GetState()).Returns(DigitalState.Low);
            mockToolHead.SetupGet(s => s.Offsets).Returns(new double[]{5,5,5, 0 } );
            mockToolHead.SetupGet(S => S.HozzleSafetyStatus).Returns(_status.Object);
            var toolheadList = new List<IHsehead>();
            toolheadList.Add(mockToolHead.Object);
            toolheadList.Add(mockToolHead.Object);
            _mockHse240.SetupGet(s => s.ToolHeads).Returns(toolheadList);
            _mockHse240.Setup(s => s.ResetLatchedErrors());
            _mockHse240.Setup(s => s.StartCNC());
            _mockHse240.SetupGet(s => s.CncSettings).Returns(new Hse.Settings.CncSettingsCommon() { PrintLoopPeriod = 1 });
            _mockHse240.SetupGet(s => s.IsAborted).Returns(false);
            _mockHse240.Setup(S => S.GetAxesFault()).Returns(false);

            int count = 0;

            _mockHse240.SetupGet(s => s.IsCnCRunning).Returns(() =>
            {
                count++;
                if (count <= 2 || count >= 7)
                    return false;
                return true;
            });


            obj = CreateObj();

            bool segmentsRemain = true;
            //Act 
            await obj.StartPrinting(_filePath);

            //Assert
            _mockHse240.Verify(s => s.StartCNC(), Times.Exactly(1));
            _stateMachine.State.Should().Be(MainState.STANDBY);

        }

        [Fact]
        public async Task StartPrinting_WontCallStartCNCBecauseCanistersAreNotReady()
        {
            //Arrange 

            PrintService obj;
            GoToStandByState();
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(true);
            _mockWorkflowFlags.SetupGet(s => s.IsCalibrated).Returns(true);
            _mockHse240.Setup(s => s.ValidateCanistersReadyToPrint(It.IsAny<List<int>>())).Returns(false);
            obj = CreateObj();

            Func<Task> act = async () => await obj.StartPrinting(_filePath);



            //Act 
            (await act.Should().ThrowAsync<EssentiumHSE240Exception>()).Which.ErrorCode.Should().Be(70104);

            //Assert

        }

        [Fact]
        public async Task StartPrinting_WontCallStartCNCBecauseIsAlreadyPrinting()
        {
            //Arrange 


            PrintService obj;
            GoToStandByState();
            _stateMachine.Fire(MainTrigger.PRINT);
            _stateMachine.Fire(MainTrigger.READY_TO_PRINT);
            _mockWorkflowFlags.SetupGet(s => s.IsHomed).Returns(true);
            _mockWorkflowFlags.SetupGet(s => s.IsCalibrated).Returns(true);

            _mockHse240.Setup(s => s.FillBuffer(It.IsAny<int>())).Returns(true);


            _mockHse240.Setup(s => s.ResetLatchedErrors());
            _mockHse240.Setup(s => s.StartCNC());
            _mockHse240.SetupGet(s => s.CncSettings).Returns(new Hse.Settings.CncSettingsCommon() { PrintLoopPeriod = 1 });
            _mockHse240.SetupGet(s => s.IsAborted).Returns(false);

            int count = 0;

            _mockHse240.SetupGet(s => s.IsCnCRunning).Returns(() =>
            {
                count++;
                if (count <= 2 || count >= 7)
                    return false;
                return true;
            });


            obj = CreateObj();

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
