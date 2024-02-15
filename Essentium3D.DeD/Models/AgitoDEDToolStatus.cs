using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using CommonNet6.Interfaces;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;
using System;
using System.Collections.Generic;

namespace Essentium3D.DeD.Models
{
    public class AgitoDEDToolStatus : IToolStatus
    {
        public IStatusItem<double> PositionX { get; private set; }

        public IStatusItem<double> PositionY { get; private set; }

        public IStatusItem<double> PositionZ { get; private set; }

        public IStatusItem<double> PositionE { get; private set; }
        public IStatusItem<ON_OFF> MotorOnE { get; private set; }

        public IStatusItem<double> VelX { get; private set; }

        public IStatusItem<double> VelY { get; private set; }

        public IStatusItem<double> VelZ { get; private set; }

        public IStatusItem<double> VelE { get; private set; }

        public IStatusItem<bool> TouchSensor { get; private set; }

        public IStatusItem<bool> WireInContact { get; private set; }

        public IStatusItem<bool> EStopPressed { get; private set; }

        public IStatusItem<double> ECurrent { get; private set; }

        public IStatusItem<HomingStatType> HomingStatX { get; private set; }

        public IStatusItem<HomingStatType> HomingStatY { get; private set; }

        public IStatusItem<HomingStatType> HomingStatZ { get; private set; }

        public IStatusItem<double> Speed => new AgitoStatusItem<double>((_toolHead.X as AgitoMainAxis), "Vel[1]", x => Math.Sqrt(Math.Pow(VelX.Value, 2) + Math.Pow(VelY.Value, 2)));


        private readonly AgitoDedToolhead _toolHead;

        public AgitoDEDToolStatus(AgitoDedToolhead toolhead)
        {
            _toolHead = toolhead;
        }

        public List<IStatusItem> CreateStatusList()
        {
            PositionX = new AgitoStatusItem<double>(_toolHead.X as AgitoMainAxis, "Pos", x => _toolHead.X.ConvertToUserUnits(x));
            PositionY = new AgitoStatusItem<double>(_toolHead.Y as AgitoMainAxis, "Pos", x => _toolHead.Y.ConvertToUserUnits(x));
            PositionZ = new AgitoStatusItem<double>(_toolHead.Z as AgitoMainAxis, "Pos", x => _toolHead.Z.ConvertToUserUnits(x));
            PositionE = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "Pos", x => _toolHead.Extruder.ConvertToUserUnits(x));
            VelX = new AgitoStatusItem<double>(_toolHead.X as AgitoMainAxis, "Vel[3]", x => _toolHead.X.ConvertToUserUnits(x));
            VelY = new AgitoStatusItem<double>(_toolHead.Y as AgitoMainAxis, "Vel[3]", x => _toolHead.Y.ConvertToUserUnits(x));
            VelZ = new AgitoStatusItem<double>(_toolHead.Z as AgitoMainAxis, "Vel[3]", x => _toolHead.Z.ConvertToUserUnits(x));
            VelE = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "Vel[3]", x => _toolHead.Extruder.ConvertToUserUnits(x));

            AgitoDigitalInput touchSensor = _toolHead.TouchSensor as AgitoDigitalInput;
            TouchSensor = new AgitoStatusItem<bool>(touchSensor.IOSource, "DInPort", x => (x & 1 << touchSensor.InputNum - 1) != 0, 
                                                    x => new TaskEvent<BoolArgs>(_toolHead, AppEvents.BLTouchDepressed, new BoolArgs() { B = x }));

            AgitoDigitalInput wireContactInput = _toolHead.WireInContact as AgitoDigitalInput;
            WireInContact = new AgitoStatusItem<bool>(wireContactInput.IOSource, "DInPort", x => (x & 1 << wireContactInput.InputNum - 1) != 0);

            AgitoDigitalInput EStopPressedInput = _toolHead.EStopPressed as AgitoDigitalInput;
            EStopPressed = new AgitoStatusItem<bool>(EStopPressedInput.IOSource, "DInPort", x => (x & 1 << EStopPressedInput.InputNum - 1) != 0, 
                                                     x => new TaskEvent<BoolArgs>(_toolHead, AppEvents.EStopPressed, new BoolArgs() { B = x }));

            ECurrent = new AgitoStatusItem<double>(_toolHead.Extruder as AgitoExtruder, "MotorCurr", x => x * AuxiliaryConstants.MILLI_A_TO_A_MULTIPLIER);
            HomingStatX = new AgitoStatusItem<HomingStatType>(_toolHead.X as AgitoMainAxis, "HomingStat", x => (HomingStatType)x);
            HomingStatY = new AgitoStatusItem<HomingStatType>(_toolHead.Y as AgitoMainAxis, "HomingStat", x => (HomingStatType)x);
            HomingStatZ = new AgitoStatusItem<HomingStatType>(_toolHead.Z as AgitoMainAxis, "HomingStat", x => (HomingStatType)x);
            MotorOnE = new AgitoStatusItem<ON_OFF>(_toolHead.Extruder as AgitoExtruder, "MotorOn", x => (ON_OFF)x);
            List<IStatusItem> statusItems = new List<IStatusItem>
            {
                PositionX,
                PositionY,
                PositionZ,
                PositionE,
                VelX,
                VelY,
                VelZ,
                VelE,
                TouchSensor,
                WireInContact,
                EStopPressed,
                ECurrent,
                HomingStatX,
                HomingStatY,
                HomingStatZ,
                MotorOnE
            };
            return statusItems;
        }
    }
}
