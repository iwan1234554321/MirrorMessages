using Mirror;
using UnityEngine;
using UnityEngine.UI;

public class UINetworkLobbyState : UINetworkState
{
    [SerializeField] private Button buttonStartServer;
    [SerializeField] private Button buttonStartClient;

    public override UINetworkStateID ID => UINetworkStateID.Lobby;

    protected override void OnActive()
    {
        buttonStartServer.onClick.AddListener(OnStartServer);
        buttonStartClient.onClick.AddListener(OnStartClient);
    }

    protected override void OnDeactive()
    {
        buttonStartServer.onClick.RemoveListener(OnStartServer);
        buttonStartClient.onClick.RemoveListener(OnStartClient);
    }

    private void OnStartServer()
    {
        NetworkManager.singleton.StartServer();
    }

    private void OnStartClient()
    {
        NetworkManager.singleton.StartClient();
    }
}
