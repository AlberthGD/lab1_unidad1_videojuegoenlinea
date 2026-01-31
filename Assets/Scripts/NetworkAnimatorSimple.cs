using Unity.Netcode;
using UnityEngine;

public class NetworkAnimatorSimple : NetworkBehaviour
{
    [Tooltip("Asigna aquí el Animator del avatar instanciado (se setea en runtime)")]
    public Animator animator;

    float lastSpeed;

    void Update()
    {
        if (animator == null) return;

        if (IsServer)
        {
            float speed = new Vector3(GetComponent<CharacterController>().velocity.x, 0, GetComponent<CharacterController>().velocity.z).magnitude;

            if (Mathf.Abs(speed - lastSpeed) > 0.05f)
            {
                lastSpeed = speed;
                SetSpeedClientRpc(speed);
            }
        }
    }

    [ClientRpc]
    void SetSpeedClientRpc(float speed)
    {
        if (animator == null) return;
        animator.SetFloat("Speed", speed);
    }
}
