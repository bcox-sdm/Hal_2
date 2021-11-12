using Essentium3D.Agito.Domain.Extensions;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Models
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
