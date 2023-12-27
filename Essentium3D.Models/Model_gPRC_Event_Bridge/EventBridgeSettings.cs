using Common.Config;

namespace Model_gRPC_Event_Bridge
{
    internal class EventBridgeSettings : HseSerializableSettings<EventBridgeSettings>
    {
        public bool UseCommsNetMQ { get; set; } = false;
        public bool IsServer { get; set; } = true;
        public string ClientEndpoint { get; set; } = "tcp://127.0.0.1:3002";
        public string ServerEndpoint { get; set; } = "tcp://127.0.0.1:3003";
    }
}
