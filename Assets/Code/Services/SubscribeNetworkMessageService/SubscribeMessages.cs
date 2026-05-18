using Mirror;

namespace SubscribeNetworkMessageService
{
    public struct SubscribedNetworkMessage : NetworkMessage
    {
        public string MessageType;
        public string MessageJson;
    }

    public struct RequestSubscriptionToMessage : NetworkMessage
    {
        public string MessageType;
        public bool   Subscribe;
    }
}
