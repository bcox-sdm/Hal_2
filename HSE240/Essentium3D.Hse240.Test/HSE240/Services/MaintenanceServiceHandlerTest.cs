using CommonApp.Events;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.API.Services;
using Essentium3D.Hse240.Error;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse240.Models;
using Essentium3D.Hse240.Models.Observers;
using Essentium3D.Hse240.Services;
using Essentium3D.Hse240.Test.Attributes;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Internal.Domain.Error;
using Essentium3D.Internal.Domain.Interfaces.Storage;
using Essentium3D.Internal.Domain.Model;
using Essentium3D.Internal.Domain.Model.Config;
using Essentium3D.Storage.Model;
using Essentium3D.Storage.Model.PrinterStatus;
using FluentAssertions;
using Moq;
using Realms;
using Stateless;

namespace Essentium3D.Hse240.Test.HSE240.Services
{
    [RealmDBCleanUpAttribute]
    public class MaintenanceServiceHandlerTest
    {

        private readonly Mock<IRepository<LastExecutedStatus>> _mockRepository;
        private readonly Mock<IRepository<MaintenanceModeTable>> _mockRepositoryModes;
        private readonly Mock<IProductBase> _mockProductBase;
        private readonly Mock<IHse240> _mockHse240;
        private StateMachine<MainState, MainTrigger> _stateMachine;
        private readonly Mock<IObserver<StatusUpdate>> _mockObserver;
        private readonly Mock<IWorkflowFlags> _mockWorkflowFlags;
        private readonly Mock<ObserversList> _mockObserversList;
        private readonly OverrideFlows _overrideFlows;
        private Realm _dbContext;
        public MaintenanceServiceHandlerTest()
        {
            _mockRepository = new Mock<IRepository<LastExecutedStatus>>();
            _mockRepositoryModes = new Mock<IRepository<MaintenanceModeTable>>();
            _mockProductBase = new Mock<IProductBase>();
            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.DISCONNECTED);
            _mockObserver = new Mock<IObserver<StatusUpdate>>();
            _mockWorkflowFlags = new Mock<IWorkflowFlags>();
            _mockHse240 = new Mock<IHse240>();
            _mockObserversList = new Mock<ObserversList>();
            Mock<IObserver<Essentium3D.Internal.Domain.Model.StatusUpdate>> mockObservable = new Mock<IObserver<Internal.Domain.Model.StatusUpdate>>();
            _mockObserversList.Setup(S => S.GetObserver<Essentium3D.Internal.Domain.Model.StatusUpdate>()).Returns(mockObservable.Object);
            _overrideFlows = new OverrideFlows() { Calibration = false };
        }

        [Fact]
        public void ShouldCreateTheObject()
        {
            //Arrange 

            //Act 
            var obj = new MaintenanceServiceHandler(_mockProductBase.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);

            //Assert
            obj.Should().NotBeNull();

        }


        [Fact]
        public void Connect_ShouldCallEnterIMaintenanceService()
        {

            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);


            _stateMachine.Configure(MainState.STANDBY)
                .Permit(MainTrigger.GO_TO_MAINTENANCE, MainState.MAINTENANCE);

            _mockHse240.Setup(S => S.OpenDoor());
            _mockHse240.Setup(S => S.MoveToPoint(100, 100, 300, true));
            _mockHse240.SetupGet(S => S.IsMoving).Returns(false);

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object,_overrideFlows);
            //Act 
            obj.Enter(MaintenanceModes.General);

            //Assert
            _mockHse240.Verify(S => S.OpenDoor(), Times.Once());
            _stateMachine.State.Should().Be(MainState.MAINTENANCE);

        }

        [Fact]
        public void Connect_ShouldDisableEventsOnEntryIMaintenanceService()
        {

            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);
            _stateMachine.Configure(MainState.STANDBY)
                .Permit(MainTrigger.GO_TO_MAINTENANCE, MainState.MAINTENANCE);

            _mockHse240.Setup(S => S.OpenDoor());
            _mockHse240.Setup(S => S.MoveToPoint(100, 100, 300, true));
            _mockHse240.SetupGet(S => S.IsMoving).Returns(false);
            _mockHse240.SetupGet(S => S.DisableEvents).Returns(HseEvents.CRITICAL_EVENT);

            // Act
            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            obj.Enter(MaintenanceModes.General);

            //Assert
            Assert.True(_mockHse240.Object.DisableEvents.HasFlag(HseEvents.AXES_CRITICAL_ERRORS));
            Assert.True(_mockHse240.Object.DisableEvents.HasFlag(HseEvents.SAFETY_SYSTEM));

        }


        [Fact]
        public async void Connect_ShouldCallExitIsPrintingIMaintenanceService()
        {

            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.MAINTENANCE);


            _stateMachine.Configure(MainState.MAINTENANCE)
                .Permit(MainTrigger.EXIT_MAINTENANCE, MainState.PAUSED)
                .Permit(MainTrigger.ENABLE_HV, MainState.ENABLING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _mockHse240.Setup(S => S.CloseDoor());
            _mockHse240.Setup(S => S.EnableHighVoltage()).Returns(true);
            _mockHse240.SetupGet(S => S.DisableEvents).Returns(HseEvents.NO_EVENT);
            _mockHse240.SetupGet(S => S.IsPrintPaused).Returns(true);
            _mockHse240.SetupGet(S => S.IsHVEnabled).Returns(true);
            _mockHse240.SetupGet(S => S.IsHomed).Returns(true);
            _mockHse240.SetupGet(S => S.IsCommutated).Returns(true);
            _mockHse240.SetupGet(S => S.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            await obj.Exit();

            //Assert
            Assert.True(!_mockHse240.Object.DisableEvents.HasFlag(HseEvents.AXES_CRITICAL_ERRORS));
            Assert.True(!_mockHse240.Object.DisableEvents.HasFlag(HseEvents.SAFETY_SYSTEM));
            _mockHse240.Verify(S => S.CloseDoor(), Times.Once());
            _mockHse240.Verify(S => S.EnableHighVoltage(), Times.Once());
            _stateMachine.State.Should().Be(MainState.PAUSED);
        }

        [Fact]
        public async void Connect_ShouldCallExitIsNotPrintingIMaintenanceService()
        {

            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.MAINTENANCE);


            _stateMachine.Configure(MainState.MAINTENANCE)
                .Permit(MainTrigger.EXIT_MAINTENANCE, MainState.PAUSED)
                .Permit(MainTrigger.ENABLE_HV, MainState.ENABLING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _mockHse240.Setup(S => S.CloseDoor());
            _mockHse240.Setup(S => S.EnableHighVoltage()).Returns(true);
            _mockHse240.SetupGet(S => S.IsPrintPaused).Returns(false);
            _mockHse240.SetupGet(S => S.IsHVEnabled).Returns(true);
            _mockHse240.SetupGet(S => S.IsHomed).Returns(true);
            _mockHse240.SetupGet(S => S.IsCommutated).Returns(true);
            _mockHse240.SetupGet(S => S.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            await obj.Exit();

            //Assert
            var currentState = _stateMachine.State;

            Assert.True(!_mockHse240.Object.DisableEvents.HasFlag(HseEvents.AXES_CRITICAL_ERRORS));
            Assert.True(!_mockHse240.Object.DisableEvents.HasFlag(HseEvents.SAFETY_SYSTEM));
            _mockHse240.Verify(S => S.CloseDoor(), Times.Once());
            _mockHse240.Verify(S => S.EnableHighVoltage(), Times.Once());
            _stateMachine.State.Should().Be(MainState.STANDBY);

        }


        [Fact]
        public async void Connect_ShouldCallExitIsNotHVEnabledIMaintenanceService()
        {

            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.MAINTENANCE);


            _stateMachine.Configure(MainState.MAINTENANCE)
                .Permit(MainTrigger.EXIT_MAINTENANCE, MainState.PAUSED)
                .Permit(MainTrigger.ENABLE_HV, MainState.ENABLING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _mockHse240.Setup(S => S.CloseDoor());
            _mockHse240.Setup(S => S.EnableHighVoltage()).Returns(true);
            _mockHse240.SetupGet(S => S.IsPrintPaused).Returns(false);
            _mockHse240.SetupGet(S => S.IsHVEnabled).Returns(false);
            _mockHse240.SetupGet(S => S.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            await obj.Exit();

            //Assert
            Assert.True(!_mockHse240.Object.DisableEvents.HasFlag(HseEvents.AXES_CRITICAL_ERRORS));
            Assert.True(!_mockHse240.Object.DisableEvents.HasFlag(HseEvents.SAFETY_SYSTEM));
            var currentState = _stateMachine.State;
            _mockHse240.Verify(S => S.CloseDoor(), Times.Once());
            _mockHse240.Verify(S => S.EnableHighVoltage(), Times.Once());
            _stateMachine.State.Should().Be(MainState.ENABLING);

        }


        [Fact]
        public async void Connect_ShouldCallExitIsEnableFalseIMaintenanceService()
        {

            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.MAINTENANCE);


            _stateMachine.Configure(MainState.MAINTENANCE)
                .Permit(MainTrigger.EXIT_MAINTENANCE, MainState.PAUSED)
                .Permit(MainTrigger.ENABLE_HV, MainState.ENABLING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _mockHse240.Setup(S => S.CloseDoor());
            _mockHse240.Setup(S => S.EnableHighVoltage()).Returns(false);
            _mockHse240.SetupGet(S => S.SafetyStatus).Returns(IOBoard.IOBoardLib.Enums.SafetyStatus.Normal);

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            await obj.Exit();

            //Assert

            Assert.True(!_mockHse240.Object.DisableEvents.HasFlag(HseEvents.AXES_CRITICAL_ERRORS));
            Assert.True(!_mockHse240.Object.DisableEvents.HasFlag(HseEvents.SAFETY_SYSTEM));
            var currentState = _stateMachine.State;
            _mockHse240.Verify(S => S.CloseDoor(), Times.Once());
            _mockHse240.Verify(S => S.EnableHighVoltage(), Times.Once());
            _stateMachine.State.Should().Be(MainState.ENABLING);

        }


        // Testing direct push
        [Fact]
        public async void CloseDoor_ShouldFailOnWrongStateIMaintenanceService()
        {
            foreach (MainState state in Enum.GetValues(typeof(MainState))
                            .Cast<MainState>()
                            .ToList())
            {
                if (state == MainState.ENABLING || state == MainState.MAINTENANCE || state == MainState.RECOVERING)
                    continue;
                //Arrange 
                MaintenanceServiceHandler obj;

                _stateMachine = new StateMachine<MainState, MainTrigger>(state);
                _mockHse240.SetupAllProperties();
                _mockHse240.Setup(S => S.CloseDoor());

                obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
                //Act 
                Action act = () => obj.CloseDoor();

                //Assert
                act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70001);
            }


        }


        [Fact]
        public async void CloseDoor_ShouldCallCloseDoorIMaintenanceService()
        {

            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.MAINTENANCE);


            _stateMachine.Configure(MainState.MAINTENANCE)
                .Permit(MainTrigger.EXIT_MAINTENANCE, MainState.PAUSED)
                .Permit(MainTrigger.ENABLE_HV, MainState.ENABLING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _mockHse240.Setup(S => S.CloseDoor());

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            obj.CloseDoor();

            //Assert
            var currentState = _stateMachine.State;
            _mockHse240.Verify(S => S.CloseDoor(), Times.Once());

        }


        [Fact]
        public async void OpenDoor_ShouldFailOnWrongStateIMaintenanceService()
        {
            foreach(MainState state in Enum.GetValues(typeof(MainState))
                            .Cast<MainState>()
                            .ToList())
            {
                if (state == MainState.ENABLING || state == MainState.MAINTENANCE || state == MainState.RECOVERING)
                    continue;
                //Arrange 
                MaintenanceServiceHandler obj;

                _stateMachine = new StateMachine<MainState, MainTrigger>(state);
                _mockHse240.SetupAllProperties();
                _mockHse240.Setup(S => S.OpenDoor());

                obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
                //Act 
                Action act = () => obj.OpenDoor();

                //Assert
                act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70001);
            }
            
            
        }

        [Fact]
        public async void OpenDoor_ShouldCallOpenDoorIMaintenanceService()
        {

            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.MAINTENANCE);


            _stateMachine.Configure(MainState.MAINTENANCE)
                .Permit(MainTrigger.EXIT_MAINTENANCE, MainState.PAUSED)
                .Permit(MainTrigger.ENABLE_HV, MainState.ENABLING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);


            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            obj.OpenDoor();

            //Assert
            var currentState = _stateMachine.State;
            _mockHse240.Verify(S => S.OpenDoor(), Times.Once());

        }



        [Fact]
        public async void SelectFile_ShouldSetPropertiesIMaintenanceService()
        {

            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);
            _mockHse240.SetupAllProperties();

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            var fileName = @"C:\GcodeFiles\Bracket.gcode";
            obj.SelectFile(fileName);

            //Assert
            var currentState = _stateMachine.State;
            _mockHse240.VerifySet(x => x.FileDirectory = Path.GetDirectoryName(fileName));
            _mockHse240.VerifySet(x => x.FileName = Path.GetFileName(fileName));
        }

        [Fact]
        public async void SelectFile_ShouldFailOnWrongStateIMaintenanceService()
        {

            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.DISCONNECTED);
            _mockHse240.SetupAllProperties();

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            var fileName = @"C:\GcodeFiles\Bracket.gcode";
            Action act = () => obj.SelectFile(fileName);

            //Assert
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70001);
        }

        [Fact]
        public async void StartCalibration_ShouldCompleteIMaintenanceService()
        {
            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);
            _mockHse240.SetupGet(S => S.IsPreHeated).Returns(true);
            _mockHse240.SetupGet(S => S.IsMaterialOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsNozzlesOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsBedOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsHomed).Returns(true);
            _mockHse240.SetupGet(S => S.IsPaused).Returns(false);
            _mockHse240.SetupGet(S => S.IsAborted).Returns(false);
            _mockHse240.SetupGet(S => S.IsCalibrated).Returns(false);


            _mockHse240.Setup(S => S.Wipe(0, WipeOptions.Blade)).Returns(true);
            _mockHse240.Setup(S => S.Wipe(1, WipeOptions.Blade)).Returns(true);
            
            _mockHse240.Setup(S => S.BedHomeRoughTouch());
            _mockHse240.Setup(S => S.OffsetsAutoCalibrationRoutine()).Returns((0, 0, 0));
            _mockHse240.Setup(S => S.BedMapping(0));

            _stateMachine.Configure(MainState.CALIBRATING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _stateMachine.Configure(MainState.STANDBY)
                .Permit(MainTrigger.CALIBRATE, MainState.CALIBRATING);


            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            obj.CalibrateMachine();

            //Assert
            _stateMachine.State.Should().Be(MainState.STANDBY);
            _mockHse240.VerifySet(s => s.IsCalibrated = true);
            _mockHse240.Verify(s => s.SwapToolhead(ToolHeadId.T0, SwapToolheadMode.PRINT_MODE), Times.Once());
            _mockHse240.Verify(s => s.SwapToolhead(ToolHeadId.T1, SwapToolheadMode.PRINT_MODE), Times.Once());
            _mockHse240.Verify(s => s.SwapToolhead(ToolHeadId.T1, SwapToolheadMode.TOUCH_MODE), Times.Once());
            _mockHse240.Verify(s => s.Wipe(0, WipeOptions.Blade), Times.Once());
            _mockHse240.Verify(s => s.Wipe(0, WipeOptions.Blade), Times.Once());
            _mockHse240.Verify(s => s.BedHomeRoughTouch(), Times.Once());
            _mockHse240.Verify(s => s.OffsetsAutoCalibrationRoutine(), Times.Once());
            _mockHse240.Verify(s => s.BedMapping(0), Times.Once());
            _mockHse240.Verify(s => s.BedMapping(1), Times.Once());

        }
        
        [Fact]
        public async void StartCalibration_ShouldFailOnWipeErrorIMaintenanceService()
        {
            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);
            _mockHse240.SetupGet(S => S.IsPreHeated).Returns(true);
            _mockHse240.SetupGet(S => S.IsMaterialOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsNozzlesOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsBedOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsHomed).Returns(true);
            _mockHse240.SetupGet(S => S.IsPaused).Returns(false);
            _mockHse240.SetupGet(S => S.IsAborted).Returns(false);
            _mockHse240.SetupGet(S => S.IsCalibrated).Returns(false);


            _mockHse240.Setup(S => S.Wipe(0, WipeOptions.Blade)).Returns(false);
            _mockHse240.Setup(S => S.Wipe(1, WipeOptions.Blade)).Returns(false);

            _mockHse240.Setup(S => S.BedHomeRoughTouch());
            _mockHse240.Setup(S => S.OffsetsAutoCalibrationRoutine()).Returns((0,0,0));
            _mockHse240.Setup(S => S.BedMapping(0));

            _stateMachine.Configure(MainState.CALIBRATING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _stateMachine.Configure(MainState.STANDBY)
                .Permit(MainTrigger.CALIBRATE, MainState.CALIBRATING);


            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            //Assert
            Action act = () => obj.CalibrateMachine();
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(60001);

        }

        [Fact]
        public async void StartCalibration_ShouldFailOnInvalidOffsetIMaintenanceService()
        {
            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);
            _mockHse240.SetupGet(S => S.IsPreHeated).Returns(true);
            _mockHse240.SetupGet(S => S.IsMaterialOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsNozzlesOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsBedOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsHomed).Returns(true);
            _mockHse240.SetupGet(S => S.IsPaused).Returns(false);
            _mockHse240.SetupGet(S => S.IsAborted).Returns(false);
            _mockHse240.SetupGet(S => S.IsCalibrated).Returns(false);


            _mockHse240.Setup(S => S.Wipe(0, WipeOptions.Blade)).Returns(true);
            _mockHse240.Setup(S => S.Wipe(1, WipeOptions.Blade)).Returns(true);

            _mockHse240.Setup(S => S.BedHomeRoughTouch());
            _mockHse240.Setup(S => S.OffsetsAutoCalibrationRoutine()).Returns((double.NaN, double.NaN, double.NaN));
            _mockHse240.Setup(S => S.BedMapping(0));

            _stateMachine.Configure(MainState.CALIBRATING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _stateMachine.Configure(MainState.STANDBY)
                .Permit(MainTrigger.CALIBRATE, MainState.CALIBRATING);


            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            //Assert
            Action act = () => obj.CalibrateMachine();
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(60004);

        }

        [Fact]
        public async void StartCalibration_ShouldFailOnWrongStateIMaintenanceService()
        {
            //Arrange 
            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.CALIBRATING);

            _stateMachine.Configure(MainState.CALIBRATING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);


            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 

            //Assert
            Action act = () => obj.CalibrateMachine();
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70001);
        }

        [Fact(Skip = "Now we Can run the calibration without preheat")]
        public async void StartCalibration_ShouldFailOnIsPreheatedIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);
            _mockHse240.SetupGet(S => S.IsPreHeated).Returns(false);
            _mockHse240.SetupGet(S => S.IsMaterialOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsNozzlesOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsBedOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsHomed).Returns(true);
            _mockHse240.SetupGet(S => S.IsPaused).Returns(false);
            _mockHse240.SetupGet(S => S.IsAborted).Returns(false);
            _mockHse240.SetupGet(S => S.IsCalibrated).Returns(false);


            _mockHse240.Setup(S => S.Wipe(0, WipeOptions.Blade)).Returns(false);

            _mockHse240.Setup(S => S.BedHomeRoughTouch());
            _mockHse240.Setup(S => S.OffsetsAutoCalibrationRoutine());
            _mockHse240.Setup(S => S.BedMapping(0));

            _stateMachine.Configure(MainState.CALIBRATING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _stateMachine.Configure(MainState.STANDBY)
                .Permit(MainTrigger.CALIBRATE, MainState.CALIBRATING);


            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 

            //Assert
            Action act = () => obj.CalibrateMachine();
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70007);
        }

        [Fact]
        public async void StartCalibration_ShouldFailOnIsMaterialOkIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);
            _mockHse240.SetupGet(S => S.IsPreHeated).Returns(true);
            _mockHse240.SetupGet(S => S.IsMaterialOk).Returns(false);
            _mockHse240.SetupGet(S => S.IsNozzlesOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsBedOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsHomed).Returns(true);
            _mockHse240.SetupGet(S => S.IsPaused).Returns(false);
            _mockHse240.SetupGet(S => S.IsAborted).Returns(false);
            _mockHse240.SetupGet(S => S.IsCalibrated).Returns(false);


            _mockHse240.Setup(S => S.Wipe(0, WipeOptions.Blade)).Returns(false);

            _mockHse240.Setup(S => S.BedHomeRoughTouch());
            _mockHse240.Setup(S => S.OffsetsAutoCalibrationRoutine());
            _mockHse240.Setup(S => S.BedMapping(0));

            _stateMachine.Configure(MainState.CALIBRATING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _stateMachine.Configure(MainState.STANDBY)
                .Permit(MainTrigger.CALIBRATE, MainState.CALIBRATING);


            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 

            //Assert
            Action act = () => obj.CalibrateMachine();
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70008);
        }

        [Fact]
        public async void StartCalibration_ShouldFailOnIsNozzleOkIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);
            _mockHse240.SetupGet(S => S.IsPreHeated).Returns(true);
            _mockHse240.SetupGet(S => S.IsMaterialOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsNozzlesOk).Returns(false);
            _mockHse240.SetupGet(S => S.IsBedOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsHomed).Returns(true);
            _mockHse240.SetupGet(S => S.IsPaused).Returns(false);
            _mockHse240.SetupGet(S => S.IsAborted).Returns(false);
            _mockHse240.SetupGet(S => S.IsCalibrated).Returns(false);


            _mockHse240.Setup(S => S.Wipe(0, WipeOptions.Blade)).Returns(false);

            _mockHse240.Setup(S => S.BedHomeRoughTouch());
            _mockHse240.Setup(S => S.OffsetsAutoCalibrationRoutine());
            _mockHse240.Setup(S => S.BedMapping(0));

            _stateMachine.Configure(MainState.CALIBRATING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _stateMachine.Configure(MainState.STANDBY)
                .Permit(MainTrigger.CALIBRATE, MainState.CALIBRATING);


            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 

            //Assert
            Action act = () => obj.CalibrateMachine();
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70009);
        }

        [Fact]
        public async void StartCalibration_ShouldFailOnIsBedOkIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);
            _mockHse240.SetupGet(S => S.IsPreHeated).Returns(true);
            _mockHse240.SetupGet(S => S.IsMaterialOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsNozzlesOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsBedOk).Returns(false);
            _mockHse240.SetupGet(S => S.IsHomed).Returns(true);
            _mockHse240.SetupGet(S => S.IsPaused).Returns(false);
            _mockHse240.SetupGet(S => S.IsAborted).Returns(false);
            _mockHse240.SetupGet(S => S.IsCalibrated).Returns(false);


            _mockHse240.Setup(S => S.Wipe(0, WipeOptions.Blade)).Returns(false);

            _mockHse240.Setup(S => S.BedHomeRoughTouch());
            _mockHse240.Setup(S => S.OffsetsAutoCalibrationRoutine());
            _mockHse240.Setup(S => S.BedMapping(0));

            _stateMachine.Configure(MainState.CALIBRATING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _stateMachine.Configure(MainState.STANDBY)
                .Permit(MainTrigger.CALIBRATE, MainState.CALIBRATING);


            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 

            //Assert
            Action act = () => obj.CalibrateMachine();
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70010);
        }

        [Fact]
        public async void StartCalibration_ShouldFailOnIsHomedIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);
            _mockHse240.SetupGet(S => S.IsPreHeated).Returns(true);
            _mockHse240.SetupGet(S => S.IsMaterialOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsNozzlesOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsBedOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsHomed).Returns(false);
            _mockHse240.SetupGet(S => S.IsPaused).Returns(false);
            _mockHse240.SetupGet(S => S.IsAborted).Returns(false);
            _mockHse240.SetupGet(S => S.IsCalibrated).Returns(false);


            _mockHse240.Setup(S => S.Wipe(0, WipeOptions.Blade)).Returns(false);

            _mockHse240.Setup(S => S.BedHomeRoughTouch());
            _mockHse240.Setup(S => S.OffsetsAutoCalibrationRoutine());
            _mockHse240.Setup(S => S.BedMapping(0));

            _stateMachine.Configure(MainState.CALIBRATING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _stateMachine.Configure(MainState.STANDBY)
                .Permit(MainTrigger.CALIBRATE, MainState.CALIBRATING);


            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 

            //Assert
            Action act = () => obj.CalibrateMachine();
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70011);
        }

        [Fact]
        public async void StartCalibration_ShouldFailOnIsPausedIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);
            _mockHse240.SetupGet(S => S.IsPreHeated).Returns(true);
            _mockHse240.SetupGet(S => S.IsMaterialOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsNozzlesOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsBedOk).Returns(true);
            _mockHse240.SetupGet(S => S.IsHomed).Returns(true);
            _mockHse240.SetupGet(S => S.IsPaused).Returns(true);
            _mockHse240.SetupGet(S => S.IsAborted).Returns(false);
            _mockHse240.SetupGet(S => S.IsCalibrated).Returns(false);


            _mockHse240.Setup(S => S.Wipe(0, WipeOptions.Blade)).Returns(false);

            _mockHse240.Setup(S => S.BedHomeRoughTouch());
            _mockHse240.Setup(S => S.OffsetsAutoCalibrationRoutine());
            _mockHse240.Setup(S => S.BedMapping(0));

            _stateMachine.Configure(MainState.CALIBRATING)
                .Permit(MainTrigger.GO_TO_STANDBY, MainState.STANDBY);

            _stateMachine.Configure(MainState.STANDBY)
                .Permit(MainTrigger.CALIBRATE, MainState.CALIBRATING);


            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 

            //Assert
            Action act = () => obj.CalibrateMachine();
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70012);
        }


        [Fact]
        public async void SetChamberTemp_ShouldCallSetChamberTempIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);

            double temp = 100;
            _mockHse240.Setup(S => S.SetChamberTemperature(temp));

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            obj.SetChamberTemperature(temp);
            //Assert

            _mockHse240.Verify(S => S.SetChamberTemperature(temp), Times.Once());
        }

        [Fact]
        public async void SetChamberTemp_ShouldFailInDisconnectedIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.DISCONNECTED);

            double temp = 100;
            _mockHse240.Setup(S => S.SetChamberTemperature(temp));

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            Action act = () => obj.SetChamberTemperature(temp);

            //Asser
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70001);
        }

        [Fact]
        public async void SetBedTemp_ShouldCallSetBedTempIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);

            double temp = 100;
            _mockHse240.Setup(S => S.SetBedTemperature(temp));

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            obj.SetBedTemperature(temp);
            //Assert

            _mockHse240.Verify(S => S.SetBedTemperature(temp), Times.Once());
        }

        [Fact]
        public async void SetBedTemp_ShouldFailInDisconnectedIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.DISCONNECTED);

            double temp = 100;
            _mockHse240.Setup(S => S.SetBedTemperature(temp));

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            Action act = () => obj.SetBedTemperature(temp);

            //Asser
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70001);
        }


        [Fact]
        public async void SetNozzleTemp_ShouldCallSetNozzleTempIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.STANDBY);

            double temp = 100;
            int toolhead = 0;

            var _toolhead = new Mock<IToolhead>();
            _toolhead.Setup(t => t.Heater.SetTemp(temp));
            _mockHse240.Setup(S => S.ToolHeads).Returns(new List<IToolhead>() { _toolhead.Object, _toolhead.Object});

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            obj.SetNozzleTemperature(temp, toolhead);
            //Assert

            _toolhead.Verify(t => t.Heater.SetTemp(temp), Times.Once());
        }

        [Fact]
        public async void SetNozzleTemp_ShouldFailInDisconnectedIMaintenanceService()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.DISCONNECTED);

            double temp = 100;
            int toolhead = 0;

            var _toolhead = new Mock<IToolhead>();
            _toolhead.Setup(t => t.Heater.SetTemp(temp));
            _mockHse240.Setup(S => S.ToolHeads).Returns(new List<IToolhead>() { _toolhead.Object, _toolhead.Object });

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            //Act 
            Action act = () => obj.SetNozzleTemperature(temp, toolhead);

            //Asser
            act.Should().Throw<EssentiumException>().Which.ErrorCode.Should().Be(70001);
        }

        [Fact]
        public async void ExtractMetaData_ShouldReturnNullWithEmptyHeaderFile()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.DISCONNECTED);

            double temp = 100;
            _mockHse240.Setup(S => S.SetBedTemperature(temp));

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            string filePath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "Assets\\Bracket_v1NoHeader.gcode";

            //Act 
            var result = obj.ExtractMetaData(filePath);

            //Assert
            result.Should().BeNull();

        }


        [Fact]
        public async void ExtractMetaData_ShouldReturnParamsWithHeaderFile()
        {
            //Arrange

            MaintenanceServiceHandler obj;

            _stateMachine = new StateMachine<MainState, MainTrigger>(MainState.DISCONNECTED);

            double temp = 100;
            _mockHse240.Setup(S => S.SetBedTemperature(temp));

            obj = new MaintenanceServiceHandler(_mockHse240.Object, _stateMachine, _mockRepository.Object, _mockRepositoryModes.Object, _mockObserversList.Object, _mockWorkflowFlags.Object, _overrideFlows);
            string filePath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "Assets\\Bracket_v1Header.gcode";

            //Act 
            var result = obj.ExtractMetaData(filePath);

            //Assert
            result.Should().NotBeNull();

        }

    }

}
