using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core;

namespace Essentium3D.Archimedes
{
    public class AxisMethods
    {

        #region Singleton
        private static AxisMethods instance = null;
        private static object padlock = new object();
        AxisMethods()
        {

        }

        public static AxisMethods Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new AxisMethods();
                    }
                }
                return instance;
            }
        }
        #endregion

        #region Single axis motion
        public void Halt(Axis axis)
        {

        }
        public void Home(Axis axis)
        {
            //logic goes here
        }

        public void MoveAbsolute(Axis axis, double position) {
        }
        public void MoveRelative(Axis axis, double distance)
        {

        }

        public void MoveVelocity(Axis axis, double velocity)
        {
            //JogVelocity equivalent in current system
        }

        public void Stop(Axis axis) {
        }
        #endregion

        #region Axis administration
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

        public void ReadPosition(Axis axis)
        {

        }

        public void ReadVelocity(Axis axis)
        {

        }

        public void ReadErrors(Axis axis)
        {

        }

        public void ReadStatus(Axis axis) { 
        }

        public void Reset(Axis axis)
        {

        }

        public void SetPosition(Axis axis, int position)
        {

        }
        #endregion

        public Axis GetAxisByCNCName(List<Axis> axes, string cncName)
        {
            return axes.Where(a => a.CNCName == cncName).FirstOrDefault();
        }

    }
}
