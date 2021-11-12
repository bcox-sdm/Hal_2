namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IPeripheralsBase
    {
        /*
         *  These are a special case because each product can have any combination of these. 
            PressureAlarm - not 240
            VacuumBed - not 240
            CalibrationSensor - both
            BuildVolumeLights1 - maybe both
            BuildVolumeLights2 - maybe both
         */

        // Peripherals are all going to machine specific Interfaces
        /// <summary>
        /// Sensor used to calibrate X,Y,Z Toolhead offset
        /// </summary>
        IDigitalInput CalibrationSensor { get; }





        /// <summary>
        /// Controls the Build Volume Lights
        /// </summary>
        IDigitalOutput BuildVolumeLights1 { get; set; }
        /// <summary>
        /// Controls the Build Volume Lights
        /// </summary>
        IDigitalOutput BuildVolumeLights2 { get; set; }






        /// <summary>
        /// Controls the Vacuum Bed Pump
        /// </summary>
        IDigitalOutput VacuumBed { get; set; }






        /// <summary>
        /// Sensor for pressure issues
        /// </summary>
        IDigitalInput PressureAlarm { get; }
    }
}