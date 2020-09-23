using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IBuilder
    {
        void CreateCommunicationPorts();
        void Build();
        void CreateAxes();
        void CreateAxesList();
        void CreateControllers();
        void CreateRegisters();
        void CreateInitialCncConfiguration();
        void CreateCncAxes();
        void CreateToolHead();
        void CreatePeripherals();

    }
}
