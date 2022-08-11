using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.DeD.Settings;
using Essentium3D.Hardware.Models;
using Essentium3D.Support.Extensions;

namespace Essentium3D.DeD.Models
{
    internal class AgitoNuburoLaser : NuburoA0650laser
    {
        private IOModule _IOPort;
        private PortId _port;
        private int _enableDOut;
        private int _powerAOut;
        private int _pulseSignalDOut;
        private int _aimingLaserDOut;
        private int _warningSignalDIn;
        private int _errorSignalDIn;
        private int _laserStatusDIn;

        public AgitoNuburoLaser(LaserSettings settings, Messenger messenger)
        {
            _port = settings.Port.ParseEnum<PortId>();
            _powerAOut = settings.PowerAOut;
            _enableDOut = settings.EnableDOut;
            _pulseSignalDOut = settings.PulseSignalDOut;
            _aimingLaserDOut = settings.AimingLaserDOut;    
            _warningSignalDIn = settings.WarningSignalDIn;
            _errorSignalDIn = settings.ErrorSignalDIn;
            _laserStatusDIn = settings.LaserStatusDIn;

            _IOPort = new IOModule(_port, messenger);
        }

        public override void Disable() => _IOPort.SetDigitalOutput(_enableDOut, false);

        public override void Enable() => _IOPort.SetDigitalOutput(_enableDOut, true);

        public override bool GetErrorSignal() => _IOPort.GetDigitalInput(_errorSignalDIn);

        public override bool GetLaserStatus() => _IOPort.GetDigitalInput(_laserStatusDIn);

        public override bool GetWarningSignal() => _IOPort.GetDigitalInput(_warningSignalDIn);

        public override void SetPower(int power) => _IOPort.SetAnalogueOutput(_powerAOut, PowerToMilliVolts(power) );

        private int PowerToMilliVolts(int power)
        {
            double alpha = (double)power/100.0;
            return (int)((alpha * MaxVoltage*1000) + (alpha - 1.0) * MinVoltage*1000);
        }

        public override void StartAiming() => _IOPort.SetDigitalOutput(_aimingLaserDOut, true);
        public override void StopAiming() => _IOPort.SetDigitalOutput(_aimingLaserDOut, false);

        public override void StartLaser() => _IOPort.SetDigitalOutput(_pulseSignalDOut, true);
        public override void StopLaser() => _IOPort.SetDigitalOutput(_pulseSignalDOut, false);


    }
}
