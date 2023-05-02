using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;
using Essentium3D.Hardware.Models;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Extensions;
using Essentium3D.Hse.Interfaces;

namespace Essentium3D.Hse240.Data
{
    public class DataManager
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

        private static HardwareCollection _hardware;

        #endregion Members

        #region Properties

        public static DataManager Instance { get; } = new DataManager();

        /// <summary>
        /// IoBoardDevice instance.
        /// </summary>
        public IoBoardV1 IoBoard => IoBoardV1.Instance;

        /// <summary>
        /// A list of hardware peripherals implementing <see cref="IHardware"/>.
        /// </summary>
        public HardwareCollection Peripherals => GetPeripherals();

        #endregion Properties

        #region Constructor

        private DataManager()
        {

        }

        #endregion Constructor

        #region Methods

        #region Public

        /// <summary>
        /// Returns the cached state of all registered hardware.
        /// </summary>
        public Dictionary<string, double> GetHardwareStateMap()
        {
            // This method decouples the consumer from any hardware models. 
            return GetHardwareState().ToDictionary(t => t.Key.GetType().Name, t => t.Value);
        }

        /// <summary>
        /// Returns the cached state of all registered hardware.
        /// </summary>
        public Dictionary<IHardware, double> GetHardwareState()
        {
            // This method serves as a dynamic list of io statuses. 
            // The alternative is to manually create an interface
            // that will be a duplicate of the hardware registered
            // here in the data manager. 

            if (!IoBoard.IsConnected() || _hardware == null)
            {
                return new Dictionary<IHardware, double>();
            }

            var digital = _hardware.All<IDigitalInput>().Cast<IHardware>();
            var analog = _hardware.All<IAnalogInput>().Cast<IHardware>();
            var collection = new Dictionary<IHardware, double>();
            var inputs = digital.Concat(analog);

            foreach (var input in inputs)
            {
                if (input is IDigitalInput)
                {
                    var value = (input as IDigitalInput).GetState().ToLogicalState().ToInt();

                    collection.Add(input, value);
                }
                if (input is IAnalogInput)
                {
                    var value = (input as IAnalogInput).Get();

                    collection.Add(input, value);
                }
            }

            return collection;
        }

        #endregion Public

        #region Private

        private static HardwareCollection GetPeripherals()
        {
            if (_hardware == null)
            {
                _hardware = new HardwareCollection(new List<IHardware>()
                {
                    new BuildVolumeDoor(),
                    new InnerBedHeater(),
                    new OuterBedHeater(),
                    new InfraredHeater1(),
                    new InfraredHeater2(),
                    new RedBuildVolumeLight(),
                    new GreenBuildVolumeLight(),
                    new YellowBuildVolumeLight(),
                    new Alarm1Light(),
                    new Alarm2Light(),
                    new SpareLight(),
                    new Canister1(),
                    new Canister2(),
                    new Canister3(),
                    new Canister4(),
                    new Canister5(),
                    new Canister6(),
                    new Button1(),
                    new Button2(),
                    new Button3(),
                    new Button4(),
                    new Button5(),
                    new Button6(),
                    new Dryer1(),
                    new Dryer2(),
                    new PwmBlower1(),
                    new PwmBlower2(),
                    new PwmLight1(),
                    new PwmLight2(),
                    new PwmFan1(),
                    new PwmFan2(),
                    new PwmFan3(),
                    new PwmFan4(),
                    new PwmFan5(),
                    new PwmFan6(),
                });
            }

            return _hardware;
        }

        #endregion Private

        #endregion Methods
    }
}
