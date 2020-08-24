namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// Jerk is time constrained in Agito Controllers
    /// </summary>
    public enum JerkType
    {
        No_Jerk = 0,
        us122 = 1,
        us244 = 2,
        us488 = 3,
        us976 = 4,
        us1952 = 5,
        us3904 = 6,
        us7808 = 7,
        us15616 = 8,
        us31232 = 9
    };

}
