using UnityEngine;

public class GravityBasicFalling : MonoBehaviour
{

    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    private void FixedUpdate()
    {
        rb.AddForce(Vector3.down * 9.81f, ForceMode.Acceleration);
    }

    #region ManualGravity

    #endregion

}