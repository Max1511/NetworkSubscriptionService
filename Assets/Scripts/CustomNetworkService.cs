using Mirror;
using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CustomNetworkService : IInitializable, IDisposable
{
    private readonly Dictionary<string, Action<string>> _handlers = new();
    private readonly Dictionary<int, HashSet<string>> _clientSubscriptions = new();

    public void Initialize()
    {
        RegisterMessages();
    }

    /// <summary>
    /// Регистрация на стороне сервера и клиента
    /// </summary>
    private void RegisterMessages()
    {
        NetworkServer.RegisterHandler<SubscriptionRequest>(OnSubscriptionRequest);
        NetworkClient.RegisterHandler<UniversalMessage>(OnUniversalMessageReceived);
    }

    /// <summary>
    /// Отправляем запрос
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="handler"></param>
    public void Subscribe<T>(Action<T> handler) where T : struct, NetworkMessage
    {
        string typeName = typeof(T).FullName;
        _handlers[typeName] = (json) => handler(JsonUtility.FromJson<T>(json));
        
        if (NetworkClient.active)
        {
            NetworkClient.Send(new SubscriptionRequest { MessageType = typeName });
        }
    }

    public void SendToSubscribed<T>(T message) where T : struct, NetworkMessage
    {
        string typeName = typeof(T).FullName;
        var universal = new UniversalMessage 
        { 
            MessageType = typeName, 
            JsonData = JsonUtility.ToJson(message) 
        };

        foreach (var conn in NetworkServer.connections.Values)
        {
            if (_clientSubscriptions.TryGetValue(conn.connectionId, out var subs) && 
                subs.Contains(typeName))
            {
                conn.Send(universal);
            }
        }
    }

    private void OnUniversalMessageReceived(UniversalMessage msg)
    {
        if (_handlers.TryGetValue(msg.MessageType, out var handler))
        {
            handler.Invoke(msg.JsonData);
        }
    }

    private void OnSubscriptionRequest(NetworkConnectionToClient conn, SubscriptionRequest msg)
    {
        if (!_clientSubscriptions.ContainsKey(conn.connectionId))
            _clientSubscriptions[conn.connectionId] = new HashSet<string>();
        
        _clientSubscriptions[conn.connectionId].Add(msg.MessageType);
        Debug.Log($"[Server] Client {conn.connectionId} subscribed to {msg.MessageType}");

        if (msg.MessageType == typeof(HelloMessage).FullName)
        {
            SendToSubscribed(new HelloMessage { Text = "Hello Client!" });
        }
    }

    /// <summary>
    /// Очищаем регистрацию обработчиков
    /// </summary>
    public void Dispose()
    {
        NetworkServer.UnregisterHandler<SubscriptionRequest>();
        NetworkClient.UnregisterHandler<UniversalMessage>();
    }
}