using Essentium3D.Agito.Core;
using Essentium3D.Archimedes.Interfaces;
using System;

namespace Essentium3D.Archimedes
{
    public class HeaterMethods : IAxisAdministrationMethods
    {
        #region Administration

        //TODO: review heaters
        public void PowerOff(Axis axis)
        {
            // motor off
        }

        public void PowerOn(Axis axis)
        {
            // motor on
        }

        public void ReadRegister(Axis axis)
        {
            throw new NotImplementedException();
        }
        public void WriteRegister(Axis axis, int register, string message)
        {
            throw new NotImplementedException();
        }

        public void ReadErrors(Axis axis) {
        }
        public void ReadTemperature(Axis axis)
        {
            throw new NotImplementedException();
        }

        public void ReadPosition(Axis axis) { }
        public void SetTemperature(Axis axis)
        {
            throw new NotImplementedException();
        }

        public void ReadStatus(Axis axis)
        {
            throw new NotImplementedException();
        }


        public void ReadVelocity(Axis axis) { }

        public void Reset(Axis axis)
        {
            throw new NotImplementedException();
        }

        public void SetPosition(Axis axis, int position) { }


        #endregion

    }
}
