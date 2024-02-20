
namespace Essentium3D.Support.Extensions
{
    public static class EnumExtensions
    {
        /// <summary>
        /// Returns the enum value from the string representation.
        /// </summary>
        public static T Parse<T>(string value) where T : new()
        {
            return value.ParseEnum<T>();
        }

    }
}
