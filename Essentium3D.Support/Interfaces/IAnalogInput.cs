namespace Essentium3D.Support.Interfaces
{
    public interface IAnalogInput : IHardware
    {
        // JJF -- This should be simplified to only a double or long Value property. 
        // every analog input doesnt need to implement gain and offset. If this is 
        // for a specific device then it should be named specifically and moved to a 
        // OEM specific location. 

        /// <summary>
        /// Gain in: Voltage = Gain*(RawInput + Offset)
        /// </summary>
        double Gain { get; set; }

        /// <summary>
        /// Offset [mV] in: Voltage = Gain*(RawInput + Offset)
        /// </summary>
        int Offset { get; set; }

        /// <summary>
        /// Returns Voltage value.
        /// </summary>
        double Get();
    }
}
