
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform player;
    public float batasJatuh = -10f;

    private Vector3 posisiAwal;
    private CharacterController controller;

    void Start()
    {
        if (player == null)
            player = transform;

        posisiAwal = player.position;
        controller = player.GetComponent<CharacterController>();
    }

    void Update()
    {
        if (player.position.y < batasJatuh)
        {
            RespawnPlayer();
        }
    }

    public void RespawnPlayer()
    {
        controller.enabled = false;

        if (Checkpoint.checkpointAktif)
        {
            player.position =
                Checkpoint.lastCheckpoint + Vector3.up * 2f;
        }
        else
        {
            player.position = posisiAwal;
        }

        controller.enabled = true;
    }
}
