using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneController : MonoBehaviour
{
    public Transform spawn1;
    public Transform spawn2;

    void OnEnable()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoadEventCompleted;
        }
    }

    void OnDisable()
    {
        if (NetworkManager.Singleton?.SceneManager != null)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnLoadEventCompleted;
        }
    }

    void OnLoadEventCompleted(string sceneName, LoadSceneMode mode,
        List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if (sceneName != "Scene3_Game") return;

        Debug.Log($"[GameSceneController] Scene loaded: {sceneName}. ClientsCompleted={clientsCompleted.Count}");

        StartCoroutine(PlaceAfterOneFrame());
    }

    IEnumerator PlaceAfterOneFrame()
    {
        yield return null;

        var ids = new List<ulong>(NetworkManager.Singleton.ConnectedClientsIds);
        ids.Sort();

        if (ids.Count > 0) Place(ids[0], spawn1);
        if (ids.Count > 1) Place(ids[1], spawn2);
    }

    void Place(ulong clientId, Transform spawn)
    {
        if (spawn == null)
        {
            Debug.LogError("[GameSceneController] Spawn transform no asignado en inspector.");
            return;
        }

        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out var client) || client.PlayerObject == null)
        {
            Debug.LogError($"[GameSceneController] No PlayerObject para clientId={clientId}");
            return;
        }

        var playerObj = client.PlayerObject;

        var nt = playerObj.GetComponent<NetworkTransform>();

        Vector3 pos = spawn.position;
        if (pos.y < 0.5f) pos.y = 1f; 
        Quaternion rot = spawn.rotation;

        var cc = playerObj.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        playerObj.transform.SetPositionAndRotation(pos, rot);

        if (cc != null) cc.enabled = true;

        if (nt != null)
        {
            nt.Teleport(pos, rot, playerObj.transform.localScale);
        }

        Debug.Log($"[GameSceneController] Placed clientId={clientId} at {spawn.name} pos={pos}");
    }
}
