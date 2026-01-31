using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class CameraFollowLocalPlayer : MonoBehaviour
{
    public Vector3 offset = new Vector3(0, 6, -8);
    public float smooth = 10f;

    Transform target;

    IEnumerator Start()
    {
        while (NetworkManager.Singleton == null ||
               NetworkManager.Singleton.LocalClient == null ||
               NetworkManager.Singleton.LocalClient.PlayerObject == null)
        {
            yield return null;
        }

        target = NetworkManager.Singleton.LocalClient.PlayerObject.transform;
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * smooth);

        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
