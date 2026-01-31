using System.Threading;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject joinPanel;
    public TMP_InputField codeInput;
    public TMP_Text statusText;

    private CancellationTokenSource _joinCts;
    private bool _joinInProgress;

    public async void OnHostClicked()
    {
        if (statusText == null) return;
        if (RelayManager.Instance == null)
        {
            statusText.text = "Falta RelayManager en la escena.";
            return;
        }

        statusText.text = "Creando sala...";
        string code = await RelayManager.Instance.CreateRelayAndStartHost(2);

        if (string.IsNullOrEmpty(code))
        {
            statusText.text = "Error creando sala. Revisa consola.";
            return;
        }

        statusText.text = "Código: " + code;

        NetworkManager.Singleton.SceneManager.LoadScene("Scene2_Lobby", UnityEngine.SceneManagement.LoadSceneMode.Single);
    }

    public void OnJoinClicked()
    {
        if (joinPanel == null)
        {
            Debug.LogError("[MainMenuUI] joinPanel NO está asignado en el Inspector.");
            return;
        }

        if (joinPanel.activeSelf)
        {
            OnCancelJoinClicked(); 
            return;
        }

        joinPanel.SetActive(true);
        if (statusText != null) statusText.text = "";
        if (codeInput != null) codeInput.text = "";
    }


    public async void OnJoinConfirmClicked()
    {
        if (_joinInProgress) return;

        string code = codeInput != null ? codeInput.text.Trim() : "";
        if (string.IsNullOrEmpty(code))
        {
            if (statusText != null) statusText.text = "Escribe un código.";
            return;
        }

        _joinInProgress = true;
        _joinCts = new CancellationTokenSource();

        if (statusText != null) statusText.text = "Uniéndose...";

        try
        {
            await RelayManager.Instance.JoinRelayAndStartClient(code);

            if (_joinCts.IsCancellationRequested)
                return;

            if (statusText != null) statusText.text = "Conectando a la sala...";

            HookClientCallbacks();
        }
        catch
        {
            if (statusText != null) statusText.text = "Falló la conexión.";
            CleanupJoinState();
        }
    }

    public void OnCancelJoinClicked()
    {
        _joinCts?.Cancel();

        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.Shutdown();
        }

        if (statusText != null) statusText.text = "";
        if (codeInput != null) codeInput.text = "";

        if (joinPanel != null) joinPanel.SetActive(false);

        CleanupJoinState();
    }


    private void HookClientCallbacks()
    {
        if (NetworkManager.Singleton == null) return;

        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        if (NetworkManager.Singleton == null) return;
        if (clientId != NetworkManager.Singleton.LocalClientId) return;

        if (statusText != null) statusText.text = "¡Conectado! Esperando Lobby...";
        CleanupJoinState();
    }

    private void OnClientDisconnected(ulong clientId)
    {
        if (NetworkManager.Singleton == null) return;
        if (clientId != NetworkManager.Singleton.LocalClientId) return;

        if (statusText != null) statusText.text = "No se pudo conectar (código incorrecto o red).";
        CleanupJoinState();
    }

    private void CleanupJoinState()
    {
        _joinInProgress = false;

        if (_joinCts != null)
        {
            _joinCts.Dispose();
            _joinCts = null;
        }
    }
}
