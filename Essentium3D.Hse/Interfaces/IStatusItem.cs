namespace Essentium3D.Hse.Interfaces
{
    public interface IStatusItem<out T> : IStatusItem
    {
        int RawValue { get; }
        T Value { get; }
    }

    public interface IStatusItem
    {
        void Update(int value);
    }
}
