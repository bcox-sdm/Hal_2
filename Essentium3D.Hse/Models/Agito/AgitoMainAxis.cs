using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Extensions;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Essentium3D.Hse.Models.Agito
{
    public class AgitoMainAxis : Axis, IMainAxis
    {
        public AxisId ID { get; }
        public IDigitalInput HomeSensor { get; }
        public double HomePosition { get; set; }
        public Register Reg_SampleMaxLimit { get; set; }
        public Register Reg_StartMaxLimitRoutine { get; set; }
        public bool GetMaxLimitRoutineStatus => Messenger.GetRegister<bool>(Reg_StartMaxLimitRoutine.ToString());
        public double GetMaxLimitSample => ConvertToUserUnits(Messenger.GetRegister<int>(Reg_SampleMaxLimit.ToString()));
        public InTargetStatType InTargetStat => (InTargetStatType)Messenger.GetParameter<int>("InTargetStat", PortIdChar);


        /// <summary>
        /// Creates an Agito main axis using the <see cref="AxisId"/> from the specified <see cref="AxisConfiguration"/>.
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="axisMessenger"></param>
        public AgitoMainAxis(AxisConfiguration configuration, Messenger axisMessenger) : this(configuration, axisMessenger, configuration.CNCName.ParseEnum<AxisId>())
        {

        }

        public AgitoMainAxis(AxisConfiguration configuration, Messenger axisMessenger, AxisId axisId) : base(configuration, axisMessenger)
        {
            HomeSensor = new AgitoDigitalInput(this, configuration.HomeSensorInput);
            HomePosition = configuration.HomePosition;
            ID = axisId;
        }

        public void SetPosition(double position)
        {
            SetPosition(position, useEncoder: false);
        }

        public void StartMaxLimitRoutine()
        {
            Messenger.SetRegister(Reg_StartMaxLimitRoutine.ToString(), true);
        }

    }
}
