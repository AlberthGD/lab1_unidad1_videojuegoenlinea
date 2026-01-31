using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMenuButton : MonoBehaviour
{
    public string mainMenuSceneName = "Scene1_MainMenu";

    public void BackToMenu()
    {
        StartCoroutine(BackRoutine());
    }

    private IEnumerator BackRoutine()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.Shutdown();
        }

        yield return null;

        if (NetworkManager.Singleton != null)
        {
            Destroy(NetworkManager.Singleton.gameObject);
        }

        if (RelayManager.Instance != null)
        {
            Destroy(RelayManager.Instance.gameObject);
        }

        SceneManager.LoadScene(mainMenuSceneName, LoadSceneMode.Single);
    }
}
