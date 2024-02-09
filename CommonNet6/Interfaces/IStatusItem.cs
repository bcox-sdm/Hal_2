namespace CommonNet6.Interfaces
{
    public interface IStatusItem<out T> : IStatusItem
    {
        int RawValue { get; }
        T Value { get; }
        string Name { get; }
    }

    public interface IStatusItem
    {
        void Update(int value);
    }
}
