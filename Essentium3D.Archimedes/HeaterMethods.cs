using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;
using Essentium3D.Archimedes.Interfaces;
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

        }

        public void WriteRegister(Axis axis, int register, string message)
        {

        }

        public void ReadTemperature(Axis axis)
        {

        }

        public void SetTemperature(Axis axis)
        {

        }

        public void ReadErrors(Axis axis)
        {

        }

        public void ReadStatus(Axis axis)
        {
        }

        public void Reset(Axis axis)
        {

        }

        public void ReadPosition(Axis axis)
        {
            throw new NotImplementedException();
        }

        public void ReadVelocity(Axis axis)
        {
            throw new NotImplementedException();
        }

        public void SetPosition(Axis axis, int position)
        {
            throw new NotImplementedException();
        }


        #endregion
    }
}
