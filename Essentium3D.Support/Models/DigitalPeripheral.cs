using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Extensions;

namespace Essentium3D.Support.Models
{
    public class DigitalPeripheral
    {
        public IDigitalOutput DigitalOutput => DigitalIo as IDigitalOutput;

        public IDigitalInput DigitalInput => DigitalIo as IDigitalInput;

        public bool IsInput => DigitalIo.IsInput();

        public IDigitalIo DigitalIo { get; }

        public DigitalPeripheral(IDigitalIo digitalIo)
        {
            DigitalIo = digitalIo;
        }
    }
}
