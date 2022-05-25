namespace Essentium3D.Hse.Interfaces
{
    public interface IStatusItemHse<out T> : IStatusItemBaseHse
    {
        int RawValue { get; }
        T Value { get; }
    }
}
