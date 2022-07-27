using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.IOBoard.IOBoardLib;
using Essentium3D.Hse240.Models;
using Essentium3D.Support.Interfaces;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Support.Models;

namespace Essentium3D.Hse240.Data
{
    public class DataManager
    {
        public static DataManager Instance { get; } = new DataManager();

        /// <summary>
        /// IoBoardDevice instance.
        /// </summary>
        public IOBoardDevice IoBoardDevice { get; } = new IOBoardDevice();

        /// <summary>
        /// A list of hardware peripherals implementing <see cref="IHardwarePeripheral"/>.
        /// </summary>
        public HardwarePeripherals Peripherals { get; } = CreateHardware();

        private DataManager()
        {

        }

        public static HardwarePeripherals CreateHardware()
        {
            return new HardwarePeripherals(new List<IHardwarePeripheral>()
            {
                new InnerBedHeater(),
                new OuterBedHeater(),
                new InfraredHeater1(),
                new InfraredHeater2(),
                new RedBuildVolumeLight(),
                new GreenBuildVolumeLight(),
                new BlueBuildVolumeLight(),
            });
        }
    }
}
