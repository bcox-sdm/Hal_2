namespace Essentium3D.Support.Interfaces
{
    public interface IAnalogInput
    {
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
        /// <returns></returns>
        double Get();
    }
}
