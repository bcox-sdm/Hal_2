using Essentium3D.Agito.Core;
using Essentium3D.Archimedes.Routines.Abstract;
using System.Collections.Generic;

namespace Essentium3D.Archimedes.Routines.AxisRoutines
{
    public class Homing : Routine
    {
        public override void DoRoutine(Axis axis)
        {
            axis.StartHoming();
            //axis.CheckHome();
        }
        public override void DoRoutine(List<Axis> axisList) {
            foreach (Axis axis in axisList) {
                axis.StartHoming();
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
