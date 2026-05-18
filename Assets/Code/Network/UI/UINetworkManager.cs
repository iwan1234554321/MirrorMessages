using Mirror;
using UnityEngine;

public class UINetworkManager : MonoBehaviour
{
    private UINetworkStateID _stateID;

    private UINetworkState[] _states;

    private void Start()
    {
        _states = GetComponentsInChildren<UINetworkState>(true);
    }

    private void Update()
    {
        if (!NetworkClient.isConnected && !NetworkServer.active)
        {
            SetUIState(UINetworkStateID.Lobby);
        }
        else if (NetworkClient.isConnected)
        {
            SetUIState(UINetworkStateID.Client);
        }
        else if (NetworkServer.active)
        {
            SetUIState(UINetworkStateID.Server);
        }
    }

    private void SetUIState(UINetworkStateID stateID)
    {
        if (_stateID == stateID)
            return;

        _stateID = stateID;

        foreach (var state in _states)
        {
            state.Deactive();
        }

        foreach (var state in _states)
        {
            if (state.ID == _stateID)
            {
                state.Active();
            }
        }
    }
}
