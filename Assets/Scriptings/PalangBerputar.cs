
using UnityEngine;

public class PalangBerputar : MonoBehaviour
{
    public float kecepatan = 100f;

    void Update()
    {
        transform.Rotate(
            0f,
            kecepatan * Time.deltaTime,
            0f,
            Space.Self
        );
    }
}
