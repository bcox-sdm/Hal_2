using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IBuilder
    {
        void Build();
        void CreateAxes();
        void CreateAxisLists();
        void CreateControllers();
        void CreateControllersList();
    }
}
