namespace Essentium3D.Hse.Interfaces
{
    public interface IMainAxisHSE : IAxisHSE
    {
        double HomePosition { get; set; }
        double MaxPositionLimit { get; }
        double MinPositionLimit { get; }
        bool IsCommutated { get; }
        /// <summary>
        /// Returns the counts for given <paramref name="userUnits"/> as defined in the property UserUnits
        /// </summary>
        /// <param name="userUnits"></param>
        /// <returns></returns>
        int ConvertToCounts(double userUnits);

        /// <summary>
        /// Returns the User Units for given <paramref name="counts"/> as defined in the property UserUnits
        /// </summary>
        /// <param name="counts"></param>
        /// <returns></returns>
        double ConvertToUserUnits(int counts);
    }
}