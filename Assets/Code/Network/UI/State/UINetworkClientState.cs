using Mirror;
using SubscribeNetworkMessageService;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public struct TestMessage : NetworkMessage
{
    public string TestText;
}

public class UINetworkClientState : UINetworkState
{
    [SerializeField] private Button buttonStopClient;
    [SerializeField] private Toggle toggleSubscription;

    private ISubscribeService _subscribeService;

    public override UINetworkStateID ID => UINetworkStateID.Client;

    [Inject]
    public void Construct(ISubscribeService subscribeService)
    {
        _subscribeService = subscribeService;
    }

    protected override void OnActive()
    {
        buttonStopClient.onClick.AddListener(OnStopClient);

        toggleSubscription.onValueChanged.AddListener(OnChangeSubscribe);

        OnChangeSubscribe(toggleSubscription.isOn);
    }

    protected override void OnDeactive()
    {
        buttonStopClient.onClick.AddListener(OnStopClient);

        toggleSubscription.onValueChanged.RemoveListener(OnChangeSubscribe);
    }

    private void OnChangeSubscribe(bool value)
    {
        if (value)
            _subscribeService.SubscribeToMessage<TestMessage>(OnTestMessage);
        else
            _subscribeService.UnsubscribeFromMessage<TestMessage>(OnTestMessage);
    }

    private void OnTestMessage(TestMessage msg)
    {
        Debug.Log($"[Server Message] : {msg.TestText}");
    }

    private void OnStopClient()
    {
        if (NetworkClient.isConnected)
        {
            NetworkManager.singleton.StopClient();
        }
    }
}
