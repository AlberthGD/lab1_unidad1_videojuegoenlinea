using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyUI : MonoBehaviour
{
    [Header("Room Code")]
    public TMP_Text roomCodeText;

    [Header("Player Panels")]
    public TMP_Text p1StatusText;
    public TMP_Text p2StatusText;

    public Transform p1PreviewAnchor;
    public Transform p2PreviewAnchor;

    [Header("Avatars")]
    public AvatarDatabase avatarDb;

    private LobbyRoom _room;
    private readonly Dictionary<ulong, LobbyPlayer> _players = new();

    private GameObject _p1Preview;
    private GameObject _p2Preview;

    void Start()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
        }

        StartCoroutine(WaitAndHookRoom());

        InvokeRepeating(nameof(RefreshPlayers), 0.1f, 0.1f);
        InvokeRepeating(nameof(CheckStartGame), 0.1f, 0.1f);
    }

    void OnDestroy()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;

        if (_room != null)
        {
            _room.RoomCode.OnValueChanged -= OnRoomCodeChanged;
        }
    }

    void OnClientConnected(ulong id)
    {
        RefreshPlayers();
        if (_room == null) StartCoroutine(WaitAndHookRoom());
    }

    void OnClientDisconnected(ulong id)
    {
        RefreshPlayers();
    }

    IEnumerator WaitAndHookRoom()
    {
        if (_room != null) yield break;

        while (_room == null)
        {
            _room = FindAnyObjectByType<LobbyRoom>();
            yield return null; // 1 frame
        }

        _room.RoomCode.OnValueChanged += OnRoomCodeChanged;
        UpdateRoomCode();
    }

    void OnRoomCodeChanged(Unity.Collections.FixedString64Bytes prev, Unity.Collections.FixedString64Bytes next)
    {
        UpdateRoomCode();
    }

    void UpdateRoomCode()
    {
        if (roomCodeText == null) return;

        if (_room == null)
        {
            roomCodeText.text = "Código: ...";
            return;
        }

        string code = _room.RoomCode.Value.ToString();
        roomCodeText.text = string.IsNullOrEmpty(code) ? "Código: ..." : ("Código: " + code);
    }

    void RefreshPlayers()
    {
        _players.Clear();

        if (NetworkManager.Singleton == null) return;

        foreach (var cc in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (cc == null || cc.PlayerObject == null) continue;

            var lp = cc.PlayerObject.GetComponent<LobbyPlayer>();
            if (lp != null) _players[cc.ClientId] = lp;
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        var ids = new List<ulong>(_players.Keys);
        ids.Sort();

        LobbyPlayer p1 = ids.Count > 0 ? _players[ids[0]] : null;
        LobbyPlayer p2 = ids.Count > 1 ? _players[ids[1]] : null;

        UpdatePanel(p1, p1StatusText, ref _p1Preview, p1PreviewAnchor);
        UpdatePanel(p2, p2StatusText, ref _p2Preview, p2PreviewAnchor);
    }

    void UpdatePanel(LobbyPlayer p, TMP_Text status, ref GameObject previewObj, Transform anchor)
    {
        if (status == null) return;

        if (p == null)
        {
            status.text = "No conectado";
            if (previewObj) Destroy(previewObj);
            return;
        }

        status.text = p.IsReady.Value ? "listo" : "no listo";

        if (avatarDb == null || avatarDb.avatarPrefabs == null || avatarDb.avatarPrefabs.Length == 0)
        {
            if (previewObj) Destroy(previewObj);
            return;
        }

        int idx = p.AvatarIndex.Value;
        if (idx >= 0 && idx < avatarDb.avatarPrefabs.Length && anchor != null)
        {
            string desiredName = avatarDb.avatarPrefabs[idx].name + "(Clone)";
            if (previewObj == null || previewObj.name != desiredName)
            {
                if (previewObj) Destroy(previewObj);

                previewObj = Instantiate(avatarDb.avatarPrefabs[idx], anchor);
                previewObj.transform.localPosition = Vector3.zero;
                previewObj.transform.localRotation = Quaternion.identity;

                previewObj.transform.localScale = Vector3.one * 1f;
                previewObj.transform.localPosition = new Vector3(0, -1.0f, 0);
                previewObj.transform.localRotation = Quaternion.Euler(0, 180f, 0);
            }
        }
        else
        {
            if (previewObj) Destroy(previewObj);
        }
    }

    public void OnSelectAvatar(int index)
    {
        if (NetworkManager.Singleton == null) return;

        var myPlayer = NetworkManager.Singleton.LocalClient?.PlayerObject?.GetComponent<LobbyPlayer>();
        if (myPlayer == null) return;

        myPlayer.SetAvatarServerRpc(index);
        UpdateUI();
    }

    public void OnToggleReady()
    {
        if (NetworkManager.Singleton == null) return;

        var myPlayer = NetworkManager.Singleton.LocalClient?.PlayerObject?.GetComponent<LobbyPlayer>();
        if (myPlayer == null) return;

        if (myPlayer.AvatarIndex.Value < 0) return;

        bool next = !myPlayer.IsReady.Value;
        myPlayer.SetReadyServerRpc(next);
    }

    void CheckStartGame()
    {
        if (NetworkManager.Singleton == null) return;
        if (!NetworkManager.Singleton.IsServer) return;
        if (!NetworkManager.Singleton.IsListening) return;

        RefreshPlayers();

        if (_players.Count < 2) return;

        foreach (var kv in _players)
        {
            var p = kv.Value;
            if (p == null) return;
            if (p.AvatarIndex.Value < 0) return;
            if (!p.IsReady.Value) return;
        }

        NetworkManager.Singleton.SceneManager.LoadScene("Scene3_Game", LoadSceneMode.Single);
        CancelInvoke(nameof(CheckStartGame));
    }
}
