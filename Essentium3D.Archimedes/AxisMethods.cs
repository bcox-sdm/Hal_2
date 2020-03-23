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
            axis.StartHome();
            do
            {
            } while (axis.HomingStat != HomingStat.HomingSuccessfully);

        }

        public void MoveAbsolute(Axis axis, double position)
        {
        }
        public void MoveRelative(Axis axis, Directions direction)
        {
            switch (direction)
            {
                case Directions.POSITIVE:
                    if (!(axis.Distance > 0))
                        axis.Distance = axis.Distance * -1;
                    break;
                case Directions.NEGATIVE:
                    if (!(axis.Distance < 0))
                        axis.Distance = axis.Distance * -1;
                    break;
                default:
                    break;
            }
            axis.JogDistance();
        }

        public void MoveVelocity(Axis axis, Directions direction)
        {
            axis.JogVelocity(direction);
        }

        public void Stop(Axis axis)
        {
            axis.Stop();
        }
        #endregion

        #region Axis administration
        public void PowerOff(Axis axis)
        {
            axis.Power(MotorStatus.OFF);
        }

        public void PowerOn(Axis axis)
        {
            axis.Power(MotorStatus.ON);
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

            Stop(axis);
            PowerOff(axis);

        }

        public void SetPosition(Axis axis, int position)
        {

        }

        public void SetDistance(Axis axis, double distance)
        {
            axis.Distance = Convert.ToInt32(distance);
        }

        public void SetVelocity(Axis axis, double velocity)
        {
            axis.SetSpeed(Convert.ToInt32(velocity));
        }
        #endregion

        public Axis GetAxisByCNCName(List<Axis> axes, string cncName)
        {
            return axes.Where(a => a.CNCName == cncName).FirstOrDefault();
        }

    }
}
