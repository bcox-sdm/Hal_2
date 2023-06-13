using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse.Settings;
using Essentium3D.Hse240.Settings;
using Essentium3D.Hardware.Models;
using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Hse.Interfaces.Peripherals;
using Essentium3D.SmartFeeder.Interfaces;
using System.Linq;
using Essentium3D.Hse.Models;
using Essentium3D.SmartFeeder.Models;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.ModelLibrary.Printer.Client;

namespace Essentium3D.Hse240.Models
{
    public partial class Hse240 : Hse240Base, IHse240
    {
        #region Description
        /*
         *	Description:
         *		Contains all peripheral definitions and controls
         *	
         *	Application:
         *		HSE 240
         *		
         *	Developer:
         *		Essentium Controls Team
         *		
         */
        #endregion Description

        public override void CreatePeripherals()
        {
            SafetyDoorSettings = SafetyDoorSettings.Load($"{_featuresPath}{FileNames.SAFETY_DOOR_PARAMS}").Save();
            //Configure Calibration Sensor
            var calSensorConfig = CalibrationSensorSettings.Load($"{_featuresPath}{FileNames.CALIBRATION_SENSOR_CONFIG}").Save();

            var calSensorAxis = Controller101Axes.First(a => a.PortIdChar == calSensorConfig.CalibrationSensorPort);
            CalibrationSensor = new AgitoDigitalInput(calSensorAxis, calSensorConfig.CalibrationSensorInput);

            var softEnablePort = Controller101Axes.First(a => a.PortIdChar == SoftEnableSettings.SoftEnablePort);
            SoftEnable = new AgitoDigitalOutput(softEnablePort, SoftEnableSettings.SoftEnableOutput);

            var config = SmartFeederSettings.Load($"{_featuresPath}{FileNames.SMART_FEEDER_PARAMS}").Save();
            SmartFeeder = new ClearCoreSmartFeeder(config.IpAddress, config.port, config.NumberOfCanisters, config.DisableHeadSwitches)
            {
                AntiWindupThreashold = config.AntiWindupThreashold,
                FeedSpeed = config.FeedSpeed,
                Ki = config.Ki,
                MaxIntegral = config.MaxIntegral,
                TorqueSetPoint = config.TorqueSetPoint,
                PulsesPerMM_Denominator = config.PulsesPerMM_Denominator,
                PulsesPerMM_Numerator = config.PulsesPerMM_Numerator,
                TorqueThreshold = config.TorqueThreshold
            };


        }

        #region Control Boards Common

        public SerialFanDevice InterfaceBoard => SerialPwmDeviceV1.Instance;

        public IOBoardStatus IOBoardStatus
        {
            get
            {
                var status = new IOBoardStatus();
                var isConnected = IoBoardV1.Instance.IsConnected();
                status.BedInTemperature = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.InnerBed) : 110;
                status.BedOutTemperature = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.OuterBed) : 120;
                status.IR1Temperature = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.IR1) : 130;
                status.IR2Temperature = isConnected ? IoBoardV1.Instance.GetHeaterTemperature(HeaterChannel.IR2) : 140;
                return status;

            }
        }

        /// <summary>
        /// Get all safety devices 
        /// </summary>
        public SafetyStatus SafetyStatus => IoBoardV1.Instance.GetSafetyFlags();

        #endregion IOBoard Common

        #region Smart Feeder v2
        public int CanisterJogSpeed { get; set; } = 4000; // TODO: Replace with mm/s once the ratio has been stablished
        public ISmartFeeder SmartFeeder { get; set; }
        #endregion Smart Feeder v2

        protected ISwapAxis SwapAxis { get; set; }

        #region Software Enable

        public SoftEnableSettings SoftEnableSettings { get; internal set; }
        #endregion Software Enable

        #region Safety Door

        public SafetyDoorSettings SafetyDoorSettings { get; internal set; }

        /// <summary>
        /// Open Safety Door
        /// </summary>
        public void OpenDoor()
        {
            if(SafetyDoorSettings.OpenIsHigh)
                IoBoardV1.Instance.SetDoorPinState(DoorState.HIGH);
            else
                IoBoardV1.Instance.SetDoorPinState(DoorState.LOW);
        }

        /// <summary>
        /// Close Safety Door
        /// </summary>
        public void CloseDoor()
        {
            if (SafetyDoorSettings.OpenIsHigh)
                IoBoardV1.Instance.SetDoorPinState(DoorState.LOW);
            else
                IoBoardV1.Instance.SetDoorPinState(DoorState.HIGH);
        }

        #endregion Safety Door

        #region VacuumBed
        PwmFan5 _vacuumBed => HardwareDevices.Single<PwmFan5>();
        public void VacuumBedSetDutyCycle(double dutyCycle)
        {
            if (!InterfaceBoard.IsConnected())
                return;

            _vacuumBed.DutyCycle = dutyCycle;
        }
        public double VacuumBedGetDutyCycle() => _vacuumBed.DutyCycle;
        public void VacuumBedSetEnable(bool enable)
        {

            if (!InterfaceBoard.IsConnected())
                return;

            _vacuumBed.Enable = enable;
        }
        public bool VacuumBedGetEnable() => _vacuumBed.Enable;
        #endregion VacuumBed

        #region Heated Bed
        public void SetBedTemperature(double temperature)
        {
            var heater = HardwareDevices.Single<InnerBedHeater>();

            if (temperature < 10)
            {
                heater.Enable = false;
            }
            else
            {
                heater.Enable = true;
            }

            heater.Setpoint = temperature;
        }

        #endregion Heated Bed

        #region Build Volume

        public BuildVolumeHeaterSettings BuildVolumeHeaterSettings { get; set; }

        /// <summary>
        /// Sets temperature for Build Volume Chamber
        /// </summary>
        /// <param name="temperature"></param>
        public void SetChamberTemperature(double temperature)
        {
            var heater1 = HardwareDevices.Single<OuterBedHeater>();
            var heater2 = HardwareDevices.Single<InfraredHeater1>();
            var heater3 = HardwareDevices.Single<InfraredHeater2>();
            var blowerSpeed = BuildVolumeBlowerSettings.AutoOnSpeed;
            var buildVolumeTempManual = (int)temperature * BuildVolumeHeaterSettings.BuildVolumeTempScaler;

            if (temperature < 10)
            {
                heater1.Enable = false;
                heater2.Enable = false;
                heater3.Enable = false;

                heater1.Setpoint = buildVolumeTempManual;
                heater2.Setpoint = buildVolumeTempManual;
                heater3.Setpoint = buildVolumeTempManual;
            }
            else
            {
                heater1.Enable = true;
                heater2.Enable = true;
                heater3.Enable = true;

                int offset_H1 = BuildVolumeHeaterSettings.BuildVolumeH1Offset;
                int offset_H2 = BuildVolumeHeaterSettings.BuildVolumeH2Offset;
                int offset_H3 = BuildVolumeHeaterSettings.BuildVolumeH3Offset;

                heater1.Setpoint = buildVolumeTempManual + offset_H1;
                heater2.Setpoint = buildVolumeTempManual + offset_H2;
                heater3.Setpoint = buildVolumeTempManual + offset_H3;
            }
            SetAllBuildVolumeBlowerFans(blowerSpeed);
        }

        #endregion Build Volume

    }

}