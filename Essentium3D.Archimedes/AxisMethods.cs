using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;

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
        public void Home(Axis axis)
        {
            axis.Home();
            //do
            //{
            //} while (axis.HomingStat != HomingStat.HomingSuccessfully);

        }

        public void MoveAbsolute(Axis axis, double position)
        {
            axis.MoveAbsolute(position);
        }
        public void MoveRelative(Axis axis, Directions direction, double distance)
        {
            axis.MoveRelative(direction, distance);
        }

        public void JogVelocity(Axis axis, Directions direction, double speed)
        {
            axis.JogVelocity(direction, speed);
        }

        public void Stop(Axis axis)
        {
            axis.Stop();
        }
        #endregion

        #region Axis administration
        public void Disable(Axis axis)
        {
            axis.Disable();
        }

        public void Enable(Axis axis)
        {
            axis.Enable();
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

        public void ReadStatus(Axis axis)
        {
        }

        public void Reset(Axis axis)
        {
            axis.Reset();
        }

        public void SetPosition(Axis axis, int position)
        {

        }

        public void SetDistance(Axis axis, double distance)
        {
            axis.Distance = Convert.ToInt32(distance);
        }

        public void SetSpeed(Axis axis, double velocity)
        {
            axis.Speed = velocity;
        }
        #endregion

        public Axis GetAxisByCNCName(List<Axis> axes, string cncName)
        {
            return axes.Where(a => a.CNCName == cncName).FirstOrDefault();
        }

    }
}
