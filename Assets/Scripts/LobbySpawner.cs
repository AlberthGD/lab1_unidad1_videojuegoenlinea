using Unity.Netcode;
using UnityEngine;

public class LobbySpawner : MonoBehaviour
{
    public NetworkObject lobbyRoomPrefab;

    void Start()
    {
        if (!NetworkManager.Singleton.IsServer) return;

        var obj = Instantiate(lobbyRoomPrefab);
        obj.Spawn(true);

        var room = obj.GetComponent<LobbyRoom>();
        if (room != null && RelayManager.Instance != null)
        {
            room.RoomCode.Value = RelayManager.Instance.LastJoinCode;
        }
    }
}
