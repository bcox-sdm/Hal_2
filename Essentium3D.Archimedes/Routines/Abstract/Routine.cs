using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
namespace Essentium3D.Archimedes.Routines.Abstract
{
    public abstract class Routine
    {
        public virtual void DoRoutine() { }

        public virtual void DoRoutine(Axis axis)
        {
            throw new NotImplementedException("You must explicitly implement this method");
        }
        public virtual void DoRoutine(List<Axis> axes)
        {
            throw new NotImplementedException("You must explicitly implement this method");
        }

        public virtual void DoRoutine(Axis axis, int distance)
        {
            throw new NotImplementedException("You must explicitly implement this method");
        }
        public virtual void DoRoutine(List<Axis> axes, int distance)
        {
            throw new NotImplementedException("You must explicitly implement this method");
        }

        public virtual void Monitor(Axis axis)
        {
            throw new NotImplementedException("You must explicitly implement this method");
        }

        public virtual void Monitor(List<Axis> axes)
        {
            throw new NotImplementedException("You must explicitly implement this method");
        }

    }
}
