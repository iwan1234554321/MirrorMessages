using Mirror;
using SubscribeNetworkMessageService;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class UINetworkServerState : UINetworkState
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Button         buttonSendMessage;
    [SerializeField] private Button         buttonStopServer;

    private SubscribeService _subscribeService;

    public override UINetworkStateID ID => UINetworkStateID.Server;

    [Inject]
    public void Construct(SubscribeService subscribeService)
    {
        _subscribeService = subscribeService;
    }

    protected override void OnActive()
    {
        buttonSendMessage.onClick.AddListener(OnSendMessage);
        buttonStopServer.onClick.AddListener(OnStopServer);
    }

    protected override void OnDeactive()
    {
        buttonSendMessage.onClick.RemoveListener(OnSendMessage);
        buttonStopServer.onClick.RemoveListener(OnStopServer);
    }

    private void OnSendMessage()
    {
        var message = new TestMessage()
        {
            TestText = inputField.text,
        };

        _subscribeService.SendToSubscribers(message);
    }

    private void OnStopServer()
    {
        if (NetworkServer.active)
        {
            NetworkManager.singleton.StopServer();
        }
    }
}
