namespace Essentium3D.Hse.Models
{
    public abstract class RegistersCommon
    {
        #region Description
        /*
         *	Description:
         *		[None]
         *	
         *	Application:
         *		[None]
         *		
         *	Developer:
         *		These common register names are the reason why we cannot combime both controller values into a single 280/240 class or list. 
         *		i.e. these values will be duplicated for both controllers
         */
        #endregion Description

        #region Properties

        public static string MAJOR { get; } = "AGenData[850]";
        public static string MINOR { get; } = "AGenData[851]";
        public static string PATCH { get; } = "AGenData[852]";
        public abstract string TEMPERATURE_REFERENCE_H1 { get; }
        public abstract string TEMPERATURE_REFERENCE_H0 { get; }
        public abstract string TEMPERATURE_H0 { get; }
        public abstract string TEMPERATURE_H1 { get; }
        public string LOCK { get; } = "AGenData[806]";     //From file: Controller103.main.pup2
        public string K2_H0 { get; } = "AGenData[803]";  //From file: Controller103.main.pup2
        public string IS_SIMULATION_T1 { get; } = "AGenData[801]";  //(GLOBAL) From file: controller101.main.pup2
        public string IS_SIMULATION_T0 { get; } = "AGenData[800]";	//From file: Controller103.main.pup2
        public string K1_H1 { get; } = "AGenData[804]";     //(GLOBAL) From file: controller101.main.pup2
        public string K2_H1 { get; } = "AGenData[805]";	//From file: Controller103.main.pup2
        public string K1_H0 { get; } = "AGenData[802]";     //(GLOBAL) From file: controller101.main.pup2

        #endregion Properties
    }
}
