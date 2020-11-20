namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IStatusItem<out T> : IStatusItemBase
    {
        int RawValue { get; }
        T Value { get; }
    }
}
