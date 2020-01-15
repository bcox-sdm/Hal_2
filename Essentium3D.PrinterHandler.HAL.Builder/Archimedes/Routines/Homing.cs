using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Wrapper;
using Essentium3D.HAL.Builder.Archimedes;
namespace Essentium3D.HAL.Builder.Archimedes.Routines
{
    public class Homing
    {
        public void DoRoutine(List<Axis> axisList) {
            foreach (Axis axis in axisList) { 
                axis.Home();

            }
        }
    }
}
