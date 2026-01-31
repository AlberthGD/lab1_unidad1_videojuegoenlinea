using Unity.Netcode;

public class LobbyPlayer : NetworkBehaviour
{
    public NetworkVariable<int> AvatarIndex = new NetworkVariable<int>(
        -1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public NetworkVariable<bool> IsReady = new NetworkVariable<bool>(
        false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        
        if (IsServer && AvatarIndex.Value < 0)
        {
            AvatarIndex.Value = (OwnerClientId == 0) ? 0 : 1;
            IsReady.Value = false;
        }

    }

    [ServerRpc]
    public void SetAvatarServerRpc(int index)
    {
        AvatarIndex.Value = index;
        IsReady.Value = false; 
    }

    [ServerRpc]
    public void SetReadyServerRpc(bool ready)
    {
        IsReady.Value = ready;
    }
}
