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

        public string PRINT_PAUSED { get; } = "AGenData[600]";	//From file: controller101.main.pup2
        public static string MAJOR { get; } = "AGenData[850]";
        public static string MINOR { get; } = "AGenData[851]";
        public static string PATCH { get; } = "AGenData[852]";

        #endregion Properties
    }
}
