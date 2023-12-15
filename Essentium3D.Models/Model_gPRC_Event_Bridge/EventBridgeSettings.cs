using Common.Config;

namespace CommonApp.Events
{
    internal class EventBridgeSettings : HseSerializableSettings<EventBridgeSettings>
    {
        public bool UseCommsNetMQ { get; } = false;
        public bool IsServer { get; } = true;
        public string ClientEndpoint { get; } = "tcp://127.0.0.1:3002";
        public string ServerEndpoint { get; } = "tcp://127.0.0.1:3003";
    }
}
