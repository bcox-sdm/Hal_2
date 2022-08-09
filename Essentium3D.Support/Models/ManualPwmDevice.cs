using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    /// <summary>
    /// Also see <seealso cref="Controllers.DigitalOutputController"/>
    /// </summary>
    /// <remarks>Implementation should only need two <see cref="Cycle": OnCycle and OffCycle.</remarks>
    public abstract class ManualPwmDevice : DigitalInputOutputBase, IPwmDevice
    {
        // Manually control a pwm signal. We can wrap the DigitalOutputController class to implement this interface 
        public int Frequency { get; set; }
        public bool Enable { get; set; }
        public double DutyCycle { get; set; }
    }
}