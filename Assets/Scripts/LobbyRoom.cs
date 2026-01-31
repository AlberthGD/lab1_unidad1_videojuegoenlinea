using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class LobbyRoom : NetworkBehaviour
{
    public NetworkVariable<FixedString64Bytes> RoomCode = new NetworkVariable<FixedString64Bytes>(
        "", NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    /*public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            RoomCode.Value = RelayManager.Instance != null ? RelayManager.Instance.LastJoinCode : "";
        }
    }*/
}
