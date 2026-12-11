using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform bunny;

    public Vector3 offset = new Vector3(0, 5, -7);

    void LateUpdate()
    {
        transform.position = bunny.position + offset;

        transform.LookAt(bunny.position + Vector3.up);
    }
}