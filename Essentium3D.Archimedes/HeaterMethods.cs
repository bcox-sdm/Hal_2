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
        public void PowerOff(CNCAxis heater)
        {
            // motor off
        }

        public void PowerOn(CNCAxis heater)
        {
            // motor on
        }

        public void ReadRegister(CNCAxis heater)
        {

        }

        public void WriteRegister(CNCAxis heater, int register, string message)
        {

        }

        public void ReadTemperature(CNCAxis heater)
        {

        }

        public void SetTemperature(CNCAxis heater)
        {

        }

        public void ReadErrors(CNCAxis heater)
        {

        }

        public void ReadStatus(CNCAxis heater)
        {
        }

        public void Reset(CNCAxis heater)
        {

        }

        public void ReadPosition(CNCAxis heater)
        {
            throw new NotImplementedException();
        }

        public void ReadVelocity(CNCAxis heater)
        {
            throw new NotImplementedException();
        }

        public void SetPosition(CNCAxis heater, int position)
        {
            throw new NotImplementedException();
        }


        #endregion
    }
}
