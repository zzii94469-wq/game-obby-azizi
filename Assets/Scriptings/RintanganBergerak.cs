
using UnityEngine;

public class RintanganBergerak : MonoBehaviour
{
    public float jarak = 3f;
    public float kecepatan = 2f;
    public int arah = 1;

    private Vector3 posisiAwal;

    void Start()
    {
        posisiAwal = transform.position;
    }

    void Update()
    {
        float gerakan = Mathf.Sin(Time.time * kecepatan) * jarak;

        transform.position = posisiAwal +
            Vector3.right * gerakan * arah;
    }
}
