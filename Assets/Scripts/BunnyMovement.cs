using UnityEngine;

public class BunnyMovement : MonoBehaviour
{
    public float speed = 3f;
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(h, 0, v).normalized;

        if (direction != Vector3.zero)
        {
            transform.position += direction * speed * Time.deltaTime;

            transform.rotation = Quaternion.LookRotation(direction);

            anim.SetBool("isMoving", true);
        }
        else
        {
            anim.SetBool("isMoving", false);
        }
    }
}