using UnityEngine;

public class ObstacleTrigger : MonoBehaviour
{
    public GameObject obstacleText;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            obstacleText.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            obstacleText.SetActive(false);
        }
    }
}