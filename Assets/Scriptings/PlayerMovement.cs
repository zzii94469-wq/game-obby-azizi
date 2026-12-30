
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float kecepatan = 5f;
    public float tinggiLompatan = 2f;
    public float gravitasi = -9.81f;

    public Animator animator;

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
            velocity.y = Mathf.Sqrt(tinggiLompatan * -2f * gravitasi);

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 gerakan = transform.right * x + transform.forward * z;

        float speed = Mathf.Clamp01(new Vector2(x, z).magnitude);

        if (animator != null)
        {
            animator.SetFloat("SpeedTest", speed, 0.1f, Time.deltaTime);
        }

        velocity.y += gravitasi * Time.deltaTime;

        Vector3 gerakanAkhir = gerakan.normalized * kecepatan + velocity;

        controller.Move(gerakanAkhir * Time.deltaTime);
    }
}
