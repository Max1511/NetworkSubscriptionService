using UnityEngine;
using Zenject;
using Mirror;

public class ClientTestHandler : ITickable
{
    private readonly CustomNetworkService _networkService;
    private bool _isSubscribed = false;

    public ClientTestHandler(CustomNetworkService networkService)
    {
        _networkService = networkService;
    }

    public void Tick()
    {
        // Проверяем: если клиент подключился, но мы еще не подписались
        if (NetworkClient.isConnected && !_isSubscribed)
        {
            SendSubscription();
            _isSubscribed = true;
        }
    }

    private void SendSubscription()
    {
        Debug.Log("[Client] Connected. Sending subscription to HelloMessage...");

        _networkService.Subscribe<HelloMessage>(msg => 
        {
            // Пункт 6 сценария
            Debug.Log($"<color=green>[Zenject Client] Received: {msg.Text}</color>");
        });
    }
}