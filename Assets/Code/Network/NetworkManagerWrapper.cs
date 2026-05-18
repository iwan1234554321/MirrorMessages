using Mirror;
using System;

public class NetworkManagerWrapper : NetworkManager
{
    public static event Action OnServerStart;
    public static event Action OnClientStart;

    public override void OnStartServer()
    {
        base.OnStartServer();

        OnServerStart?.Invoke();
    }

    public override void OnClientConnect()
    {
        base.OnClientConnect();

        OnClientStart?.Invoke();
    }
}
