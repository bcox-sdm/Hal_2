using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Essentium3D.DesktopApps.Domain;
using Svg;
using System;
using System.Data.SqlTypes;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using PixelFormat = System.Drawing.Imaging.PixelFormat;

namespace Essentium3D.Hse240.TestHMI.ViewModels
{
    public partial class MainViewModel
    {
        #region Commands
        private void ConfigurAdvanceCommands()
        {
            _JogXPlus = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Xplus), (object o) => true);
            _JogXLess = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Xless), (object o) => true);
            _JogYPlus = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Yplus), (object o) => true);
            _JogYLess = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Yless), (object o) => true);
            _JogZPlus = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Zplus), (object o) => true);
            _JogZLess = new DelegateCommand(async p => await JogMethod(API.gRPC.JogDirectionEnum.Zless), (object o) => true);

            _HomeX = new DelegateCommand(async p => await HomeMethod(API.gRPC.HomeAxis.X), (object o) => true);
            _HomeY = new DelegateCommand(async p => await HomeMethod(API.gRPC.HomeAxis.Y), (object o) => true);
            _HomeZ = new DelegateCommand(async p => await HomeMethod(API.gRPC.HomeAxis.Z), (object o) => true);
            _HomeXY = new DelegateCommand(async p => await HomeMethod(API.gRPC.HomeAxis.Xy), (object o) => true);
            _HomeAll = new DelegateCommand(async p => await HomeMethod(API.gRPC.HomeAxis.All), (object o) => true);


            _Park = new DelegateCommand(async p => await ParkMethod(), (object o) => true);
            _WipeBlade = new DelegateCommand(async p => await WipeMethod(API.gRPC.WipeOptionsEnum.Blade), (object o) => true);
            _WipeBrush = new DelegateCommand(async p => await WipeMethod(API.gRPC.WipeOptionsEnum.Brush), (object o) => true);
            _WipeBoth = new DelegateCommand(async p => await WipeMethod(API.gRPC.WipeOptionsEnum.Both), (object o) => true);

            _MovetoPoint = new DelegateCommand(async p => await MoveToPointMethod(), (object o) => true);
            _Extrude = new DelegateCommand(async p => await ExtrudeMethod(), (object o) => true);
            _Retract = new DelegateCommand(async p => await RetractMethod(), (object o) => true);

            _T0Thinner = new DelegateCommand(async p => await UpdateT0OffsetAsync(false), (object o) => true);
            _T0Thicker = new DelegateCommand(async p => await UpdateT0OffsetAsync(true), (object o) => true);
            _T1Thinner = new DelegateCommand(async p => await UpdateT1OffsetAsync(false), (object o) => true);
            _T1Thicker = new DelegateCommand(async p => await UpdateT1OffsetAsync(true), (object o) => true);

            _ForceZpos = new DelegateCommand(async p => await ForceZPosition(), (object o) => true);
            _IncreasezNewZPos = new DelegateCommand(p => IncreaseNewZPos(), (object o) => true);
            _DecreasezNewZPos = new DelegateCommand(p => DecreaseNewZPos(), (object o) => true);

            _H0OnOff = new DelegateCommand(async p => await H0OnOffMethod(), (object o) => true);
            _H0SetTemp = new DelegateCommand(async p => await H0SetTempMethod(p), (object o) => true);

            _H1OnOff = new DelegateCommand(async p => await H1OnOffMethod(), (object o) => true);
            _H1SetTemp = new DelegateCommand(async p => await H1SetTempMethod(p), (object o) => true);

            _T1XReduce = new DelegateCommand(async p => await UpdateT1XOffsetAsync(false), (object o) => true);
            _T1XIncrease = new DelegateCommand(async p => await UpdateT1XOffsetAsync(true), (object o) => true);

            _T1YReduce = new DelegateCommand(async p => await UpdateT1YOffsetAsync(false), (object o) => true);
            _T1YIncrease = new DelegateCommand(async p => await UpdateT1YOffsetAsync(true), (object o) => true);

            _T0FanOnOff = new DelegateCommand(async p => await T0FanOnOffMethod(), (object o) => true);
            _T0FanSetDuty = new DelegateCommand(async p => await T0FanSetDutyMethod(p), (object o) => true);

            _T1FanOnOff = new DelegateCommand(async p => await T1FanOnOffMethod(), (object o) => true);
            _T1FanSetDuty = new DelegateCommand(async p => await T1FanSetDutyMethod(p), (object o) => true);

            _VacuumOnOff = new DelegateCommand(async p => await VacuumOnOffMethod(), (object o) => true);
            _VacuumSetDuty = new DelegateCommand(async p => await VacuumSetDutyMethod(p), (object o) => true);

            _LightOnOff = new DelegateCommand(async p => await LightOnOffMethod(), (object o) => true);

            _SwapToolHead = new DelegateCommand(async p => await SwapToolHeadMethod(true), (object o) => true);
            _SwapToolHeadTouchMode = new DelegateCommand(async p => await SwapToolHeadMethod(false), (object o) => true);
        }


        public ICommand SwapToolHead => _SwapToolHead;
        private DelegateCommand _SwapToolHead;

        public ICommand SwapToolHeadTouchMode => _SwapToolHeadTouchMode;
        private DelegateCommand _SwapToolHeadTouchMode;

        public ICommand JogXPlus => _JogXPlus;
        private DelegateCommand _JogXPlus;

        public ICommand JogXLess => _JogXLess;
        private DelegateCommand _JogXLess;

        public ICommand JogYPlus => _JogYPlus;
        private DelegateCommand _JogYPlus;

        public ICommand JogYLess => _JogYLess;
        private DelegateCommand _JogYLess;

        public ICommand JogZPlus => _JogZPlus;
        private DelegateCommand _JogZPlus;

        public ICommand JogZLess => _JogZLess;
        private DelegateCommand _JogZLess;

        public ICommand HomeX => _HomeX;
        private DelegateCommand _HomeX;

        public ICommand HomeY => _HomeY;
        private DelegateCommand _HomeY;

        public ICommand HomeZ => _HomeZ;
        private DelegateCommand _HomeZ;

        public ICommand HomeXY => _HomeXY;
        private DelegateCommand _HomeXY;

        public ICommand HomeAll => _HomeAll;
        private DelegateCommand _HomeAll;

        public ICommand Park => _Park;
        private DelegateCommand _Park;

        public ICommand WipeBlade => _WipeBlade;
        private DelegateCommand _WipeBlade;

        public ICommand WipeBrush => _WipeBrush;
        private DelegateCommand _WipeBrush;

        public ICommand WipeBoth => _WipeBoth;
        private DelegateCommand _WipeBoth;

        public ICommand MovetoPoint => _MovetoPoint;
        private DelegateCommand _MovetoPoint;


        public ICommand Extrude => _Extrude;
        private DelegateCommand _Extrude;

        public ICommand Retract => _Retract;
        private DelegateCommand _Retract;

        public ICommand T0Thinner => _T0Thinner;
        private DelegateCommand _T0Thinner;

        public ICommand T0Thicker => _T0Thicker;
        private DelegateCommand _T0Thicker;

        public ICommand T1Thinner => _T1Thinner;
        private DelegateCommand _T1Thinner;

        public ICommand T1Thicker => _T1Thicker;
        private DelegateCommand _T1Thicker;

        public ICommand T1XIncrease => _T1XIncrease;
        private DelegateCommand _T1XIncrease;

        public ICommand T1XReduce => _T1XReduce;
        private DelegateCommand _T1XReduce;

        public ICommand T1YIncrease => _T1YIncrease;
        private DelegateCommand _T1YIncrease;

        public ICommand T1YReduce => _T1YReduce;
        private DelegateCommand _T1YReduce;

        public ICommand ForceZpos => _ForceZpos;
        private DelegateCommand _ForceZpos;

        public ICommand IncreasezNewZPos => _IncreasezNewZPos;
        private DelegateCommand _IncreasezNewZPos;

        public ICommand DecreasezNewZPos => _DecreasezNewZPos;
        private DelegateCommand _DecreasezNewZPos;


        public ICommand H0OnOff => _H0OnOff;
        private DelegateCommand _H0OnOff;

        public ICommand H0SetTemp => _H0SetTemp;
        private DelegateCommand _H0SetTemp;

        public ICommand H1OnOff => _H1OnOff;
        private DelegateCommand _H1OnOff;

        public ICommand H1SetTemp => _H1SetTemp;
        private DelegateCommand _H1SetTemp;


        public ICommand T0FanOnOff => _T0FanOnOff;
        private DelegateCommand _T0FanOnOff;

        public ICommand T0FanSetDuty => _T0FanSetDuty;
        private DelegateCommand _T0FanSetDuty;

        public ICommand T1FanOnOff => _T1FanOnOff;
        private DelegateCommand _T1FanOnOff;

        public ICommand T1FanSetDuty => _T1FanSetDuty;
        private DelegateCommand _T1FanSetDuty;

        public ICommand VacuumOnOff => _VacuumOnOff;
        private DelegateCommand _VacuumOnOff;

        public ICommand VacuumSetDuty => _VacuumSetDuty;
        private DelegateCommand _VacuumSetDuty;

        public ICommand LightOnOff => _LightOnOff;
        private DelegateCommand _LightOnOff;
        #endregion
        #region Events
        private void SubscribeAdvanceDataEvents()
        {
            GatedEventBase.Subscribe(CommonEvents.T0ZOffset, T0ZOffsetHandler);
            GatedEventBase.Subscribe(CommonEvents.T1ZOffset, T1ZOffsetHandler);
            GatedEventBase.Subscribe(CommonEvents.T1XOffset, T1XOffsetHandler);
            GatedEventBase.Subscribe(CommonEvents.T1YOffset, T1YOffsetHandler);

            GatedEventBase.Subscribe(CommonEvents.PwmFan2Enabled, T0FanOnOffHandler);
            GatedEventBase.Subscribe(CommonEvents.PwmFan2DutyCycle, T0FanDutyHandler);

            GatedEventBase.Subscribe(CommonEvents.PwmFan4Enabled, T1FanOnOffHandler);
            GatedEventBase.Subscribe(CommonEvents.PwmFan4DutyCycle, T1FanDutyHandler);

            GatedEventBase.Subscribe(CommonEvents.PwmFan5Enabled, VacuumOnOffHandler);
            GatedEventBase.Subscribe(CommonEvents.PwmFan5DutyCycle, VacuumDutyHandler);


            GatedEventBase.Subscribe(CommonEvents.TriagedEvent, TriageEventHandlerVacuumAlarm);
            GatedEventBase.Subscribe(CommonEvents.VacuumPressure, VacuumPressureHandler);

            GatedEventBase.Subscribe(CommonEvents.PwmFan1Enabled, T0HeatBreakFanOnOffHandler);
            GatedEventBase.Subscribe(CommonEvents.PwmFan1DutyCycle, T0HeatBreakFanDutyHandler);
            GatedEventBase.Subscribe(CommonEvents.PwmFan3Enabled, T1HeatBreakFanOnOffHandler);
            GatedEventBase.Subscribe(CommonEvents.PwmFan3DutyCycle, T1HeatBreakFanDutyHandler);

            GatedEventBase.Subscribe(CommonEvents.PwmLight1Enabled, LightOnOffHandler);


            GatedEventBase.Subscribe(AppEvents.ActiveToolHeadId, ActiveToolHeadIdHandler);
            GatedEventBase.Subscribe(AppEvents.ActiveToolHeadMode, ActiveToolHeadModeHandler);

            GatedEventBase.Subscribe(CommonEvents.TouchSensed, TouchSensedHandler);
            GatedEventBase.Subscribe(CommonEvents.TouchSensed1, TouchSensed1Handler);
        }


        private void TouchSensedHandler(IDescribe Sender, GatedEventBase Event, BoolArgs args)
        {
            if (ActiveToolHeadID == 1)
                return;
            IsSensorToolHeadTouch = ValidateTouchSensed(0, args.B);
        }

        private void TouchSensed1Handler(IDescribe Sender, GatedEventBase Event, BoolArgs args)
        {
            if (ActiveToolHeadID == 0)
                return;
            IsSensorToolHeadTouch = ValidateTouchSensed(1, args.B);
        }

        private bool ValidateTouchSensed(int ToolHead,bool isTouch ) {
            return ToolHead == ActiveToolHeadID && IsTouchModeToolHead && isTouch;
        }


        private int ActiveToolHeadID;

        private void ActiveToolHeadModeHandler(IDescribe Sender, GatedEventBase Event, IntArgs args)
        {
            bool isTocuhMode = args.I == 1 ? false : true;
            IsTouchModeToolHead = isTocuhMode;
        }

        private void ActiveToolHeadIdHandler(IDescribe Sender, GatedEventBase Event, IntArgs args)
        {
            ActiveToolHeadID = args.I;
            var T0isEnable = args.I == 0;
            Dispatcher.CurrentDispatcher.Invoke(() =>
            {
                TOImage = GenerateToolHeadIcon(T0isEnable);
                T1Image = GenerateToolHeadIcon(!T0isEnable);
            });

        }


        private void LightOnOffHandler(IDescribe Sender, GatedEventBase Event, BoolArgs args)
        {
            LightEnable = args.B;
        }


        private void VacuumPressureHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            VacuumPressure = args.D;


        }

        private void TriageEventHandlerVacuumAlarm(IDescribe Sender, GatedEventBase ThisEvent, HseEventArgs args)
        {
            if (args.ErrorCode == (int)HseEvents.VACUUM_BED_PRESSURE && args.Model == ModelNames.Controller0)
            {
                VacuumAlarm = true;
                if (args.Severity == ErrorSeverity.ResolveError)
                {
                    VacuumAlarm = false;
                }
            }
        }

        private void VacuumOnOffHandler(IDescribe Sender, GatedEventBase Event, BoolArgs args)
        {
            VacuumEnable = args.B;
        }

        private void VacuumDutyHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            VacuumDutyCycle = args.D;
        }

        private void T0FanOnOffHandler(IDescribe Sender, GatedEventBase Event, BoolArgs args)
        {
            T0FanEnable = args.B;
        }

        private void T0FanDutyHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            T0FanDutyCycle = args.D;
        }

        private void T1FanOnOffHandler(IDescribe Sender, GatedEventBase Event, BoolArgs args)
        {
            T1FanEnable = args.B;
        }

        private void T1FanDutyHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            T1FanDutyCycle = args.D;
        }

        private void T0HeatBreakFanOnOffHandler(IDescribe Sender, GatedEventBase Event, BoolArgs args)
        {
            T0HeatBreakFanEnable = args.B;
        }

        private void T0HeatBreakFanDutyHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            T0HeatBreakFanDutyCycle = args.D;
        }

        private void T1HeatBreakFanOnOffHandler(IDescribe Sender, GatedEventBase Event, BoolArgs args)
        {
            T1HeatBreakFanEnable = args.B;
        }

        private void T1HeatBreakFanDutyHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            T1HeatBreakFanDutyCycle = args.D;
        }


        private void T0ZOffsetHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            T0AmmountThickerThinnerAmmountMessage = $"{args.D.ToString("0.##")} mm";
        }

        private void T1ZOffsetHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            T1AmmountThickerThinnerAmmountMessage = $"{args.D.ToString("0.##")} mm";
        }

        private void T1XOffsetHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            T1XAmmountOffsetMessage = $"{args.D.ToString("0.##")} mm";
        }

        private void T1YOffsetHandler(IDescribe Sender, GatedEventBase Event, DoubleArgs args)
        {
            T1YAmmountOffsetMessage = $"{args.D.ToString("0.##")} mm";
        }

        #endregion

        #region Methods

        private bool ValidateIsSomethingRunning()
        {
            return Jogging is not null || Homing is not null || MoveToPoint is not null || Extruding is not null || Retracting is not null || Wiping is not null;
        }

        Grpc.Core.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty> Jogging;
        public async Task JogMethod(API.gRPC.JogDirectionEnum Direction)
        {
            try
            {
                if (ValidateIsSomethingRunning())
                {
                    return;
                }
                Jogging = _advanceServiceClient.JogAsync(new API.gRPC.JogRequest() { Direction = Direction, Distance = distanceIndexToDistance() });
                await Jogging;
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Jog:\n {ex.Message}");
            }
            Jogging = null;
        }

        Grpc.Core.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty> Homing;
        public async Task HomeMethod(API.gRPC.HomeAxis Direction)
        {
            try
            {
                if (ValidateIsSomethingRunning())
                {
                    return;
                }
                Homing = _advanceServiceClient.HomeAsync(new API.gRPC.HomeRequest() { Axis = Direction });
                await Homing;
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Home:\n {ex.Message}");
            }
            Homing = null;
        }

        public async Task ParkMethod()
        {
            try
            {
                if (ValidateIsSomethingRunning())
                {
                    return;
                }
                await _advanceServiceClient.ParkAsync(new Google.Protobuf.WellKnownTypes.Empty());
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Jog:\n {ex.Message}");
            }
        }

        Grpc.Core.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty> Wiping;
        public async Task WipeMethod(API.gRPC.WipeOptionsEnum wipeOptions)
        {
            try
            {
                if (ValidateIsSomethingRunning())
                {
                    return;
                }
                var wipeCommand = new API.gRPC.WipeMessage()
                {
                    Mode = wipeOptions
                };
                Wiping =  _advanceServiceClient.WipeAsync(wipeCommand);
                await Wiping;
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Wipe:\n {ex.Message}");
            }
            Wiping = null;
        }

        Grpc.Core.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty> MoveToPoint;
        public async Task MoveToPointMethod()
        {
            try
            {
                if (ValidateIsSomethingRunning())
                {
                    return;
                }
                MoveToPoint = _advanceServiceClient.MoveToPositionAsync(new API.gRPC.Position() { X = MovePositionX, Y = MovePositionY, Z = MovePositionZ });
                await MoveToPoint;
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Jog:\n {ex.Message}");
            }
            MoveToPoint = null;
        }

        Grpc.Core.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty> Extruding;
        public async Task ExtrudeMethod()
        {
            try
            {
                if (ValidateIsSomethingRunning())
                {
                    return;
                }
                Extruding = _advanceServiceClient.ExtrudeAsync(new API.gRPC.JogExtruderRequest() { Distance = ExtruderDistance, Velocity = ExtruderVelocity, Toolhead = ExtrudeToolHeadIndex });
                await Extruding;
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Jog:\n {ex.Message}");
            }
            Extruding = null;
        }

        Grpc.Core.AsyncUnaryCall<Google.Protobuf.WellKnownTypes.Empty> Retracting;
        public async Task RetractMethod()
        {
            try
            {
                if (ValidateIsSomethingRunning())
                {
                    return;
                }
                Retracting = _advanceServiceClient.RetractAsync(new API.gRPC.JogExtruderRequest() { Distance = ExtruderDistance, Velocity = ExtruderVelocity, Toolhead = ExtrudeToolHeadIndex });
                await Retracting;
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on Jog:\n {ex.Message}");
            }
            Retracting = null;
        }

        private double distanceIndexToDistance()
        {
            switch (JogDistanceIndex)
            {
                case 0:
                    return 0.1;
                case 1:
                    return 1;
                case 2:
                    return 10;
                case 3:
                    return 25;
                case 4:
                    return 50;
                case 5:
                    return 100;
            }

            return 10;
        }


        public async Task UpdateT0OffsetAsync(bool isIncrement)
        {
            try
            {
                await _advanceServiceClient.UpdateT0OffsetAsync(new API.gRPC.UpdateOffset() { Ammount = _ThickerThinnerAmmount, IsIncrement = isIncrement });
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on layer correction:\n {ex.Message}");
            }
            Retracting = null;
        }

        public async Task UpdateT1OffsetAsync(bool isIncrement)
        {
            try
            {
                await _advanceServiceClient.UpdateT1OffsetAsync(new API.gRPC.UpdateOffset() { Ammount = _ThickerThinnerAmmount, IsIncrement = isIncrement });
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on layer correction:\n {ex.Message}");
            }
            Retracting = null;
        }

        public async Task UpdateT1XOffsetAsync(bool isIncrement)
        {
            try
            {
                await _advanceServiceClient.UpdateT1XOffsetAsync(new API.gRPC.UpdateOffset() { Ammount = _ThickerThinnerAmmount, IsIncrement = isIncrement });
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on layer correction:\n {ex.Message}");
            }
            Retracting = null;
        }

        public async Task UpdateT1YOffsetAsync(bool isIncrement)
        {
            try
            {
                await _advanceServiceClient.UpdateT1YOffsetAsync(new API.gRPC.UpdateOffset() { Ammount = _ThickerThinnerAmmount, IsIncrement = isIncrement });
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on layer correction:\n {ex.Message}");
            }
            Retracting = null;
        }

        public async Task ForceZPosition()
        {
            try
            {
                await _advanceServiceClient.ForceZPositionAsync(new API.gRPC.ForceZPositionMessage() { NewPosition = NewZPosition });
            }
            catch (Exception ex)
            {
                _dialogCoordinator.ShowError("Error message", $"Error on force Z position:\n {ex.Message}");
            }
            Retracting = null;
        }

        private void IncreaseNewZPos()
        {
            NewZPosition = NewZPosition + _ZPosIncreaseAmmount;
        }

        private void DecreaseNewZPos()
        {
            NewZPosition = NewZPosition - _ZPosIncreaseAmmount;
        }


        private async Task H0OnOffMethod()
        {
            try
            {
                await _advanceServiceClient.TurnT0HeaterOnOffAsync(new API.gRPC.TunrHeaterOnOff() { TurnOn = Axes[4].MotorOn });
            }
            catch { }
        }

        private async Task H0SetTempMethod(object Temp)
        {
            try
            {
                double newTemp = (double)Temp;
                await _advanceServiceClient.setT0TemperatureAsync(new API.gRPC.SetTemperature() { NewTemperature = newTemp });
            }
            catch { }
        }

        private async Task H1OnOffMethod()
        {
            try
            {
                await _advanceServiceClient.TurnT1HeaterOnOffAsync(new API.gRPC.TunrHeaterOnOff() { TurnOn = Axes[5].MotorOn });
            }
            catch { }
        }

        private async Task H1SetTempMethod(object Temp)
        {
            try
            {
                double newTemp = (double)Temp;
                await _advanceServiceClient.setT1TemperatureAsync(new API.gRPC.SetTemperature() { NewTemperature = newTemp });
            }
            catch { }
        }


        private async Task T0FanOnOffMethod()
        {
            try
            {
                await _advanceServiceClient.TurnT0FanOnOffAsync(new API.gRPC.TunrHeaterOnOff() { TurnOn = T0FanEnable });
            }
            catch { }
        }

        private async Task T0FanSetDutyMethod(object duty)
        {
            try
            {
                double newDuty = (double)duty;
                await _advanceServiceClient.setT0FanDutyAsync(new API.gRPC.SetDuty() { DutyPercentage = newDuty });
            }
            catch { }
        }

        private async Task T1FanOnOffMethod()
        {
            try
            {
                await _advanceServiceClient.TurnT1FanOnOffAsync(new API.gRPC.TunrHeaterOnOff() { TurnOn = T1FanEnable });
            }
            catch { }
        }

        private async Task T1FanSetDutyMethod(object duty)
        {
            try
            {
                double newDuty = (double)duty;
                await _advanceServiceClient.setT1FanDutyAsync(new API.gRPC.SetDuty() { DutyPercentage = newDuty });
            }
            catch { }
        }

        private async Task VacuumOnOffMethod()
        {
            try
            {
                await _advanceServiceClient.TurnVacuumOnOffAsync(new API.gRPC.TunrHeaterOnOff() { TurnOn = VacuumEnable });
            }
            catch { }
        }

        private async Task VacuumSetDutyMethod(object duty)
        {
            try
            {
                double newDuty = (double)duty;
                await _advanceServiceClient.setVacuumDutyAsync(new API.gRPC.SetDuty() { DutyPercentage = newDuty });
            }
            catch { }
        }

        private async Task LightOnOffMethod()
        {
            try
            {
                await _advanceServiceClient.TurnLightOnOffAsync(new API.gRPC.TunrHeaterOnOff() { TurnOn = LightEnable });
            }
            catch { }
        }

        private async Task SwapToolHeadMethod(bool SwapToolHead)
        {
            try
            {
                IsProcessingSwapToolHead = true;
                int switchToolHead = ActiveToolHeadID == 0 ? 1 : 0;
                if (!SwapToolHead) {
                    switchToolHead = ActiveToolHeadID;
                }

                await _advanceServiceClient.SwapToolHeadAsync(new API.gRPC.SwapToolHeadMessage() { ActiveToolhead = switchToolHead, TouchMode = IsTouchModeToolHead });

            }
            catch { }
            IsProcessingSwapToolHead = false;
        }


        private ImageSource GenerateToolHeadIcon(bool Enable)
        {
            var fillColor = Enable ? "#30B1DA" : "#A2B6BC";
            var s = SvgDocument.FromSvg<SvgDocument>($"<svg width=\"100\" height=\"124\" viewBox=\"0 0 100 124\" fill=\"none\" xmlns=\"http://www.w3.org/2000/svg\">\r\n<path fill-rule=\"evenodd\" clip-rule=\"evenodd\" d=\"M11.1111 0H88.8889C91.8357 0 94.6619 1.18766 96.7456 3.30171C98.8294 5.41575 100 8.28301 100 11.2727V84.1509C100 88.04 98 91.4782 95.0556 93.5073L50 124L4.88889 93.5073C1.94445 91.4782 0 88.04 0 84.1509V11.2727C0 5.01636 4.94444 0 11.1111 0ZM61.6867 49.6534L70.0474 57.153C74.7376 61.3942 74.8905 64.3423 71.2199 69.0489L56.4867 87.979C55.4162 89.272 54.2436 90.1513 52.9691 90.6168C51.5417 91.0823 50.0633 91.0823 48.6868 90.6168C47.3613 90.1513 46.1888 89.272 45.1692 87.979L30.436 69.0489C26.7654 64.2906 26.7654 61.1873 31.6085 57.153L39.9692 49.6534H61.6867ZM44.3025 28.9648H57.5063C62.5024 28.9648 65.8161 32.5853 64.7965 36.9816L63.2161 44.1709C62.8592 45.6191 61.6357 46.6018 60.2083 46.6018H41.6006C40.9008 46.6068 40.2204 46.3683 39.6731 45.9259C39.1257 45.4835 38.7444 44.8641 38.5928 44.1709L37.0124 36.9816C36.0948 32.8439 39.6124 28.9648 44.3025 28.9648Z\" fill=\"{fillColor}\"/>\r\n</svg>");
            var bitmap = s.Draw();

            var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            var bitmapData = bitmap.LockBits(
                rect,
                ImageLockMode.ReadWrite,
                PixelFormat.Format32bppArgb);
            var size = (rect.Width * rect.Height) * 4;

            var source = BitmapSource.Create(
                          bitmap.Width,
                          bitmap.Height,
                          bitmap.HorizontalResolution,
                          bitmap.VerticalResolution,
                          PixelFormats.Bgra32,
                                  null,
                                  bitmapData.Scan0,
                          size,
                          bitmapData.Stride);
            source.Freeze();

            return source;

        }

        #endregion

        #region Notify Properties
        private int _JogDistanceIndex = 0;
        public int JogDistanceIndex
        {
            get => _JogDistanceIndex;
            set => SetProperty(ref _JogDistanceIndex, value);
        }


        private double _JogDistance = 10;
        public double JogDistance
        {
            get => _JogDistance;
            set => SetProperty(ref _JogDistance, value);
        }


        private int _ExtrudeToolHeadIndex = 0;
        public int ExtrudeToolHeadIndex
        {
            get => _ExtrudeToolHeadIndex;
            set => SetProperty(ref _ExtrudeToolHeadIndex, value);
        }

        private double _MovePositionX = 0;
        public double MovePositionX
        {
            get => _MovePositionX;
            set => SetProperty(ref _MovePositionX, value);
        }

        private double _MovePositionY = 0;
        public double MovePositionY
        {
            get => _MovePositionY;
            set => SetProperty(ref _MovePositionY, value);
        }

        private double _MovePositionZ = 0;
        public double MovePositionZ
        {
            get => _MovePositionZ;
            set => SetProperty(ref _MovePositionZ, value);
        }

        private double _ExtruderDistance = 10;
        public double ExtruderDistance
        {
            get => _ExtruderDistance;
            set => SetProperty(ref _ExtruderDistance, value);
        }

        private double _ExtruderVelocity = 10;
        public double ExtruderVelocity
        {
            get => _ExtruderVelocity;
            set => SetProperty(ref _ExtruderVelocity, value);
        }


        private static double _ThickerThinnerAmmount = .05;

        private string _ThickerThinnerAmmountMessage = $"{_ThickerThinnerAmmount.ToString("0.##")} mm";
        public string ThickerThinnerAmmountMessage
        {
            get => _ThickerThinnerAmmountMessage;
            set => SetProperty(ref _ThickerThinnerAmmountMessage, value);
        }

        private string _T0AmmountThickerThinnerAmmountMessage = "0 mm";
        public string T0AmmountThickerThinnerAmmountMessage
        {
            get => _T0AmmountThickerThinnerAmmountMessage;
            set => SetProperty(ref _T0AmmountThickerThinnerAmmountMessage, value);
        }

        private string _T1AmmountThickerThinnerAmmountMessage = "0 mm";
        public string T1AmmountThickerThinnerAmmountMessage
        {
            get => _T1AmmountThickerThinnerAmmountMessage;
            set => SetProperty(ref _T1AmmountThickerThinnerAmmountMessage, value);
        }

        private string _T1XAmmountOffsetMessage = "0 mm";
        public string T1XAmmountOffsetMessage
        {
            get => _T1XAmmountOffsetMessage;
            set => SetProperty(ref _T1XAmmountOffsetMessage, value);
        }

        private string _T1YAmmountOffsetMessage = "0 mm";
        public string T1YAmmountOffsetMessage
        {
            get => _T1YAmmountOffsetMessage;
            set => SetProperty(ref _T1YAmmountOffsetMessage, value);
        }

        private static double _ZPosIncreaseAmmount = .05;
        private double _NewZPosition = 0;
        public double NewZPosition
        {
            get => _NewZPosition;
            set => SetProperty(ref _NewZPosition, value);
        }

        private double _T0FanDutyCycle = 0;
        public double T0FanDutyCycle
        {
            get => _T0FanDutyCycle;
            set => SetProperty(ref _T0FanDutyCycle, value);
        }

        private bool _T0FanEnable = false;
        public bool T0FanEnable
        {
            get => _T0FanEnable;
            set => SetProperty(ref _T0FanEnable, value);
        }

        private double _T1FanDutyCycle = 0;
        public double T1FanDutyCycle
        {
            get => _T1FanDutyCycle;
            set => SetProperty(ref _T1FanDutyCycle, value);
        }


        private bool _T1FanEnable = false;
        public bool T1FanEnable
        {
            get => _T1FanEnable;
            set => SetProperty(ref _T1FanEnable, value);
        }


        private double _VacuumDutyCycle = 0;
        public double VacuumDutyCycle
        {
            get => _VacuumDutyCycle;
            set => SetProperty(ref _VacuumDutyCycle, value);
        }


        private bool _VacuumEnable = false;
        public bool VacuumEnable
        {
            get => _VacuumEnable;
            set => SetProperty(ref _VacuumEnable, value);
        }

        private double _VacuumPressure = 0;
        public double VacuumPressure
        {
            get => _VacuumPressure;
            set => SetProperty(ref _VacuumPressure, value);
        }


        private bool _VacuumAlarm = false;
        public bool VacuumAlarm
        {
            get => _VacuumAlarm;
            set => SetProperty(ref _VacuumAlarm, value);
        }

        private double _T0HeatBreakFanDutyCycle = 0;
        public double T0HeatBreakFanDutyCycle
        {
            get => _T0HeatBreakFanDutyCycle;
            set => SetProperty(ref _T0HeatBreakFanDutyCycle, value);
        }

        private bool _T0HeatBreakFanEnable = false;
        public bool T0HeatBreakFanEnable
        {
            get => _T0HeatBreakFanEnable;
            set => SetProperty(ref _T0HeatBreakFanEnable, value);
        }

        private double _T1HeatBreakFanDutyCycle = 0;
        public double T1HeatBreakFanDutyCycle
        {
            get => _T1HeatBreakFanDutyCycle;
            set => SetProperty(ref _T1HeatBreakFanDutyCycle, value);
        }


        private bool _T1HeatBreakFanEnable = false;
        public bool T1HeatBreakFanEnable
        {
            get => _T1HeatBreakFanEnable;
            set => SetProperty(ref _T1HeatBreakFanEnable, value);
        }

        private bool _LightEnable = false;
        public bool LightEnable
        {
            get => _LightEnable;
            set => SetProperty(ref _LightEnable, value);
        }

        private bool _IsProcessingSwapToolHead = false;
        public bool IsProcessingSwapToolHead
        {
            get => _IsProcessingSwapToolHead;
            set => SetProperty(ref _IsProcessingSwapToolHead, value);
        }

        private bool _IsTouchModeToolHead = false;
        public bool IsTouchModeToolHead
        {
            get => _IsTouchModeToolHead;
            set => SetProperty(ref _IsTouchModeToolHead, value);
        }

        private bool _IsSensorToolHeadTouch = false;
        public bool IsSensorToolHeadTouch
        {
            get => _IsSensorToolHeadTouch;
            set => SetProperty(ref _IsSensorToolHeadTouch, value);
        }

        private ImageSource _TOImage;
        public ImageSource TOImage
        {
            get => _TOImage;
            set => SetProperty(ref _TOImage, value);
        }

        private ImageSource _T1Image;
        public ImageSource T1Image
        {
            get => _T1Image;
            set => SetProperty(ref _T1Image, value);
        }
        #endregion
    }
}
