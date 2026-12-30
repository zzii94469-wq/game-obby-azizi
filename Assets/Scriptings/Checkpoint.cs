
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public static Vector3 lastCheckpoint;
    public static bool checkpointAktif = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            lastCheckpoint = transform.position;
            checkpointAktif = true;

            Debug.Log("CHECKPOINT BERHASIL DISIMPAN!");
        }
    }
}
