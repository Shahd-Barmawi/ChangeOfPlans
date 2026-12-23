using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform bunny;

    Vector3 offset;

    void Start()
    {
        offset = transform.position - bunny.position;
    }

    void LateUpdate()
    {
        transform.position = bunny.position + offset;
    }
}