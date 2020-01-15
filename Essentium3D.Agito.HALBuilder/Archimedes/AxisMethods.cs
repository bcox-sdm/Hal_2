using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Wrapper;

namespace Essentium3D.HAL.Builder.Archimedes
{
    public static class AxisMethods
    {
        #region Single axis motion
        public static void Halt(this Axis axis)
        {

        }
        public static void Home(this Axis axis)
        {
            //logic goes here
        }

        public static void MoveAbsolute(this Axis axis, int position) {
        }
        public static void MoveRelative(this Axis axis, int position)
        {

        }

        public static void MoveVelocity(this Axis axis, double speed)
        {
            //JogVelocity equivalent in current system
        }

        public static void Stop(this Axis axis) {
        }
        #endregion

        #region Axis administration
        public static void PowerOff(this Axis axis)
        {
            // motor off
        }

        public static void PowerOn(this Axis axis)
        {
            // motor on
        }

        public static void ReadRegister(this Axis axis)
        {

        }

        public static void WriteRegister(this Axis axis, int register, string message)
        {

        }

        public static void ReadPosition(this Axis axis)
        {

        }

        public static void ReadVelocity(this Axis axis)
        {

        }

        public static void ReadErrors(this Axis axis)
        {

        }

        public static void ReadStatus(this Axis axis) { 
        }

        public static void Reset(this Axis axis)
        {

        }

        public static void SetPosition(this Axis axis, int position)
        {

        }
        #endregion

    }
}
