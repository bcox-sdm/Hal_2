using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse.Settings;
using Essentium3D.Hse240.Settings;
using Essentium3D.Hardware.Models;
using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Hse.Interfaces.Peripherals;
using Essentium3D.SmartFeeder.Interfaces;
using System.Linq;

namespace Essentium3D.Hse240.Models
{
    public partial class Hse240 : Hse240Base, IHse240
    {
        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Application:
         *		[None]
         *		
         *	Developer:
         *		[None]
         *		
         */
        #endregion Description

        #region Members

        #endregion Members

        #region Properties

        public SerialFanDevice InterfaceBoard => SerialPwmDeviceV1.Instance;
        // Peripherals
        public BuildVolumeHeaterSettings BuildVolumeHeaterSettings { get; set; }
        public SoftEnableSettings SoftEnableSettings { get; internal set; }

        protected ISwapAxis SwapAxis { get; set; }

        public ISmartFeeder SmartFeeder { get; set; }
        public int CanisterJogSpeed { get; set; } = 4000; // TODO: Replace with mm/s once the ratio has been stablished

        #endregion Properties


        #region Methods

        #region Public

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

        #endregion Public

        #region Protected


        #endregion Protected

        #region Private

        #endregion Private

        #endregion Methods
    }

}