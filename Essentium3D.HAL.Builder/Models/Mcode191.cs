using System;
using Essentium3D.HAL.Builder.Data;

namespace Essentium3D.HAL.Builder.Models
{
    /// <summary>
    /// Sets IR1 temp and waits until it reaches temp
    /// </summary>
    public class Mcode191 : McodeRequestSetBlocking
    {
        public Mcode191()
        {
            var registers = DataManager.Instance.Registers101;
            var gcu = new GCodeUtilities();

            // Define request register.
            RequestReg = gcu.GetRegisterIntFromString(registers.MCODE_REQUEST_IR1);

            // Define a dictionary of arguments for this Mcode and their corresponding setpoint registers. 
            SetPointReg.Add('S', gcu.GetRegisterIntFromString(registers.MCODE_SETPOINT_IR1));
        }
    }
}
