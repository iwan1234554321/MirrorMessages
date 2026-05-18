using Mirror;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace SubscribeNetworkMessageService
{
    public interface ISubscribeService
    {
        void SubscribeToMessage<T>(Action<T> handler) where T : struct, NetworkMessage;
        void UnsubscribeFromMessage<T>(Action<T> handler) where T : struct, NetworkMessage;
    }

    public class SubscribeService : ISubscribeService, IInitializable, IDisposable
    {
        private Dictionary<int, HashSet<string>>   _subscribedClients  = new();
        private Dictionary<string, Action<string>> _subscribedMessages = new();

        private void SubscribedNetworkMessage(SubscribedNetworkMessage msg)
        {
            if (_subscribedMessages.TryGetValue(msg.MessageType, out var handler))
                handler.Invoke(msg.MessageJson);
        }

        private void RequestSubscriptionToMessage(NetworkConnectionToClient conn, RequestSubscriptionToMessage request)
        {
            if (request.Subscribe)
            {
                if (!_subscribedClients.ContainsKey(conn.connectionId))
                    _subscribedClients[conn.connectionId] = new HashSet<string>();

                _subscribedClients[conn.connectionId].Add(request.MessageType);

                var message = new TestMessage()
                {
                    TestText = "HelloClient!",
                };

                SendToSubscribers(message);
            }
            else
            {
                if (_subscribedClients.ContainsKey(conn.connectionId))
                {
                    _subscribedClients[conn.connectionId].Remove(request.MessageType);

                    if (_subscribedClients[conn.connectionId].Count == 0)
                        _subscribedClients.Remove(conn.connectionId);
                }
            }
        }

        private void OnServerStart()
        {
            NetworkServer.RegisterHandler<RequestSubscriptionToMessage>(RequestSubscriptionToMessage);
        }

        private void OnClientStart()
        {
            NetworkClient.RegisterHandler<SubscribedNetworkMessage>(SubscribedNetworkMessage);
        }

        public void Initialize()
        {
            NetworkManagerWrapper.OnServerStart += OnServerStart;
            NetworkManagerWrapper.OnClientStart += OnClientStart;
        }

        public void Dispose()
        {
            NetworkManagerWrapper.OnServerStart -= OnServerStart;
            NetworkManagerWrapper.OnClientStart -= OnClientStart;
        }

        public void SubscribeToMessage<T>(Action<T> handler) where T : struct, NetworkMessage
        {
            var messageType = typeof(T).FullName;

            _subscribedMessages[messageType] = (json) =>
            {
                var message = JsonUtility.FromJson<T>(json);

                handler?.Invoke(message);
            };

            var requestSubscribe = new RequestSubscriptionToMessage
            {
                MessageType = messageType,
                Subscribe = true,
            };

            NetworkClient.Send(requestSubscribe);
        }

        public void UnsubscribeFromMessage<T>(Action<T> handler) where T : struct, NetworkMessage
        {
            var messageType = typeof(T).FullName;

            _subscribedMessages.Remove(messageType);

            var requestSubscribe = new RequestSubscriptionToMessage
            {
                MessageType = messageType,
                Subscribe = false,
            };

            NetworkClient.Send(requestSubscribe);
        }

        public void SendToSubscribers<T>(T message) where T : struct, NetworkMessage
        {
            var messageType = typeof(T).FullName;
            var messageJson = JsonUtility.ToJson(message);

            var subscribedMessage = new SubscribedNetworkMessage
            {
                MessageType = messageType,
                MessageJson = messageJson
            };

            foreach (var connection in NetworkServer.connections.Values)
            {
                if (_subscribedClients.TryGetValue(connection.connectionId, out var subs) && subs.Contains(messageType))
                {
                    connection.Send(subscribedMessage);
                }
            }
        }
    }
}
