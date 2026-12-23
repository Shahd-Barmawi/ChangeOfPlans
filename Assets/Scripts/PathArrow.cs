using UnityEngine;

/// <summary>
/// Displays a guiding arrow at the start of the game to point the bunny toward a target path.
/// </summary>
public class PathArrow : MonoBehaviour
{
    [Header("References")]
    public Transform bunny;
    public Transform target;

    [Header("Bobbing Animation")]
    public float bobHeight = 0.25f;
    public float bobSpeed = 3f;

    [Header("Auto Hide")]
    public bool hideWhenReached = true;
    public float hideDistance = 2f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        gameObject.SetActive(true);
    }

    void Update()
    {
        // Gentle up-and-down motion to draw the player's attention.
        float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = startPosition + Vector3.up * yOffset;

        if (target != null)
        {
            Vector3 lookDirection = target.position - transform.position;
            lookDirection.y = 0f;

            if (lookDirection.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection);
            }

            if (hideWhenReached && bunny != null)
            {
                float distance = Vector3.Distance(bunny.position, target.position);
                if (distance <= hideDistance)
                {
                    gameObject.SetActive(false);
                }
            }
        }
    }
}
