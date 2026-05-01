using Mirror;

/// <summary>
/// Универсальный контейнер
/// </summary>
public struct UniversalMessage : NetworkMessage
{
    public string MessageType;
    public string JsonData;
}