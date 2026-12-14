//Makes objects with rigidbody fly with the provided speed in their local X axis direction (transform.right)
using UnityEngine;

public class InitialVelocity : MonoBehaviour
{
    public float speed = 5f;

    void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = transform.right * speed;
    }
}
