using Unity.Netcode;
using UnityEngine;

public class PlayerAvatarVisual : NetworkBehaviour
{
    public AvatarDatabase avatarDb;
    public Transform visualRoot;   

    private GameObject _current;
    private LobbyPlayer _lobbyPlayer;
    private CharacterController _cc;

    public override void OnNetworkSpawn()
    {
        _lobbyPlayer = GetComponent<LobbyPlayer>();
        _cc = GetComponent<CharacterController>();

        _lobbyPlayer.AvatarIndex.OnValueChanged += (_, __) => Refresh();
        Refresh();
    }

    void Refresh()
    {
        if (_current) Destroy(_current);

        int idx = _lobbyPlayer.AvatarIndex.Value;
        if (idx < 0 || avatarDb == null || idx >= avatarDb.avatarPrefabs.Length) return;
        if (visualRoot == null) visualRoot = transform;

        _current = Instantiate(avatarDb.avatarPrefabs[idx], visualRoot);

        _current.transform.localPosition = Vector3.zero;
        _current.transform.localRotation = Quaternion.identity;
        _current.transform.localScale = Vector3.one;

        var netAnim = GetComponent<NetworkAnimatorSimple>();
        if (netAnim != null)
            netAnim.animator = _current.GetComponentInChildren<Animator>();


        if (_cc != null)
        {
            float baseY = _cc.center.y - (_cc.height * 0.5f);

            _current.transform.localPosition = new Vector3(0f, baseY * -1f, 0f);
        }
    }
}
