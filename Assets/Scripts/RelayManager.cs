using System;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

public class RelayManager : MonoBehaviour
{
    public static RelayManager Instance { get; private set; }

    public string LastJoinCode { get; private set; } = "";

    private UnityTransport _transport;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (NetworkManager.Singleton != null)
            _transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        else
            _transport = FindAnyObjectByType<UnityTransport>();
        if (_transport == null)
            Debug.LogError("No encontré UnityTransport. Agrega UnityTransport y asígnalo en NetworkManager > Network Transport.");
    }

    public async Task InitServicesAsync()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
            await UnityServices.InitializeAsync();

        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }

    public async Task<string> CreateRelayAndStartHost(int maxPlayers = 2)
    {
        try
        {
            await InitServicesAsync();
            if (_transport == null) return "";

            Allocation alloc = await RelayService.Instance.CreateAllocationAsync(maxPlayers - 1);
            string joinCode = await RelayService.Instance.GetJoinCodeAsync(alloc.AllocationId);

            string ip = alloc.RelayServer.IpV4;               
            ushort port = (ushort)alloc.RelayServer.Port;

            byte[] allocationIdBytes = alloc.AllocationIdBytes;
            byte[] key = alloc.Key;
            byte[] connectionData = alloc.ConnectionData;

            byte[] hostConnectionData = alloc.ConnectionData;

            bool isSecure = false;

            _transport.SetRelayServerData(ip, port, allocationIdBytes, key, connectionData, hostConnectionData, isSecure);

            LastJoinCode = joinCode;

            Debug.Log($"[Relay] Host listo. JoinCode={joinCode} ip={ip}:{port} secure={isSecure}");
            NetworkManager.Singleton.StartHost();

            return joinCode;
        }
        catch (Exception e)
        {
            Debug.LogError("[Relay] Error creando Host Relay: " + e);
            return "";
        }
    }

    public async Task JoinRelayAndStartClient(string joinCode)
    {
        try
        {
            await InitServicesAsync();
            if (_transport == null) return;

            joinCode = joinCode.Trim();
            if (string.IsNullOrEmpty(joinCode))
            {
                Debug.LogError("Join code vacío.");
                return;
            }

            JoinAllocation joinAlloc = await RelayService.Instance.JoinAllocationAsync(joinCode);

            string ip = joinAlloc.RelayServer.IpV4;           
            ushort port = (ushort)joinAlloc.RelayServer.Port;

            byte[] allocationIdBytes = joinAlloc.AllocationIdBytes;
            byte[] key = joinAlloc.Key;
            byte[] connectionData = joinAlloc.ConnectionData;
            byte[] hostConnectionData = joinAlloc.HostConnectionData;

            bool isSecure = false;
            _transport.SetRelayServerData(ip, port, allocationIdBytes, key, connectionData, hostConnectionData, isSecure);

            LastJoinCode = joinCode;

            Debug.Log($"[Relay] Cliente conectando. JoinCode={joinCode} ip={ip}:{port} secure={isSecure}");
            NetworkManager.Singleton.StartClient();
        }
        catch (Exception e)
        {
            Debug.LogError("[Relay] Error uniéndose a Relay: " + e);
        }
    }
}
