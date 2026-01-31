using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : NetworkBehaviour
{
    public float speed = 5f;

    CharacterController _cc;
    float _serverH, _serverV;

    public override void OnNetworkSpawn()
    {
        _cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name != "Scene3_Game")
            return;

        if (IsOwner)
            SendInputServerRpc(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        if (IsServer)
        {
            Vector3 move = new Vector3(_serverH, 0f, _serverV);
            if (move.sqrMagnitude > 1f) move.Normalize();
            _cc.SimpleMove(move * speed);
        }
    }

    [ServerRpc]
    void SendInputServerRpc(float h, float v)
    {
        _serverH = h;
        _serverV = v;
    }
}
