using Unity.Netcode;
using UnityEngine;

public class TransportFailureWatcher : MonoBehaviour
{
    void Start()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnTransportFailure += OnTransportFailure;
    }

    void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnTransportFailure -= OnTransportFailure;
    }

    void OnTransportFailure()
    {
        Debug.LogError("TRANSPORT FAILURE: Relay falló. Debes recrear allocation y reiniciar NetworkManager.");
        NetworkManager.Singleton.Shutdown();
    }
}
