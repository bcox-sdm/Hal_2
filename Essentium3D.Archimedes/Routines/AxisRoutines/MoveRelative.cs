using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Archimedes.Routines.Abstract;
using Essentium3D.Agito.Core;
namespace Essentium3D.Archimedes.Routines.AxisRoutines
{
    public class MoveRelative : Routine
    {
        public override void DoRoutine(Axis axis, int distance)
        {
            axis.JogDistance(distance);
        }
    }
}
