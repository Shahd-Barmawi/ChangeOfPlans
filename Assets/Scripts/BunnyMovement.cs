using UnityEngine;

public class BunnyMovement : MonoBehaviour
{
    public float speed = 3f;

    Animator anim;
    Rigidbody rb;

    Vector3 direction;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        direction = new Vector3(-h, 0, -v).normalized;

        if (direction != Vector3.zero)
        {
            anim.SetBool("isMoving", true);
        }
        else
        {
            anim.SetBool("isMoving", false);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(
            direction.x * speed,
            rb.linearVelocity.y,
            direction.z * speed
        );

        if (direction != Vector3.zero)
        {
            rb.MoveRotation(
                Quaternion.LookRotation(direction)
            );
        }
    }
}