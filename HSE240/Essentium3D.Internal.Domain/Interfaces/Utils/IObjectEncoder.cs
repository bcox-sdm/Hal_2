namespace Essentium3D.Internal.Domain.Interfaces.Utils
{
    public interface IObjectEncoder<T> where T : class
    {
        T DecodeFromString(string aString);
        string EncodeToString(T anObject);
    }
}