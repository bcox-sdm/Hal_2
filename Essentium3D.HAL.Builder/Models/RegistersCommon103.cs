namespace Essentium3D.HAL.Builder.Models
{
    public class RegistersCommon103 : RegistersCommon
    {
        #region Properties

        public sealed override string TEMPERATURE_REFERENCE_H1 { get; } = "AGenData[302]";	//From file: Controller103.tempcontrol.pup2
        public sealed override string TEMPERATURE_REFERENCE_H0 { get; } = "AGenData[301]"; //From file: Controller103.tempcontrol.pup2
        public sealed override string TEMPERATURE_H1 { get; } = "DUserParam[1]";	//From file: Controller103.tempcontrol.pup2
        public sealed override string TEMPERATURE_H0 { get; } = "CUserParam[1]";   //From file: Controller103.tempcontrol.pup2

        #endregion Properties
    }
}
