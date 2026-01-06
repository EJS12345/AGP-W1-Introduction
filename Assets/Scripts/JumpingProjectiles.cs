using Unity.VisualScripting;
using UnityEngine;

public class JumpingProjectiles : MonoBehaviour
{
    public float jumpForce = 6f;
    public bool isGrounded;
    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.x)
        isGrounded = false;
        }
}
void OnColissionEnter(Collision collision)
{
    if (collision.gameObject.CompareTag("Ground"))
        isGrounded = true;
}

