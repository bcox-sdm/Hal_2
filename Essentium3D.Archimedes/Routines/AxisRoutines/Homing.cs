using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;
using Essentium3D.Archimedes.Routines.Abstract;
namespace Essentium3D.Archimedes.Routines.AxisRoutines
{
    public class Homing : Routine
    {
        public override void DoRoutine(Axis axis)
        {
            axis.StartHome();
            //axis.CheckHome();
        }
        public override void DoRoutine(List<Axis> axisList) {
            foreach (Axis axis in axisList) {
                axis.StartHome();
                //axis.CheckHome();
            }
        }

        public override void Monitor(Axis axis)
        {
            //axis.CheckHome();
        }

        public override void Monitor(List<Axis> axes)
        {
            foreach(Axis axis in axes)
            {
                //axis.CheckHome();
            }
        }
    }
}
