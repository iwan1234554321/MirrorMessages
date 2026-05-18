using UnityEngine;

public abstract class UINetworkState : MonoBehaviour
{
    public abstract UINetworkStateID ID { get; }

    protected abstract void OnActive();
    protected abstract void OnDeactive();

    public void Active()
    {
        gameObject.SetActive(true);

        OnActive();
    }

    public void Deactive()
    {
        OnDeactive();

        gameObject.SetActive(false);
    }
}
