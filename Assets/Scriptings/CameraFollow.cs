
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    public Vector3 offset = new Vector3(0f, 5f, -7f);

    public float kecepatanKamera = 5f;

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 posisiTujuan = player.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            posisiTujuan,
            kecepatanKamera * Time.deltaTime
        );

        transform.LookAt(player.position + Vector3.up * 1.5f);
    }
}
