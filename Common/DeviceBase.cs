
namespace Common
{
    public class DeviceBase
    {
        public DeviceBase()
        {
        }

        public void Log(string message)
        {
            Logger.WriteDebug(message);
        }
    }
}
