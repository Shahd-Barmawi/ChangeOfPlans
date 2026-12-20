using UnityEngine;
using TMPro;

public class ObstacleTrigger : MonoBehaviour
{
    public GameObject standingTree;
    public GameObject fallenTree;
    public GameObject blockedRoad;
    public TMP_Text missionText;

    public float fallDuration = 1.5f;

    bool planChanged = false;
    bool falling = false;

    float elapsed = 0f;

    Quaternion startRotation;
    Vector3 startPosition;

    void Start()
    {
        standingTree.SetActive(true);
        fallenTree.SetActive(false);
        blockedRoad.SetActive(false);

        startRotation = standingTree.transform.rotation;
        startPosition = standingTree.transform.position;

        missionText.text = "Let's go home!";
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !planChanged)
        {
            planChanged = true;
            falling = true;

            blockedRoad.SetActive(true);

            missionText.text =
                "Oh! The road is blocked.";
        }
    }

    void Update()
    {
        if (falling)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / fallDuration
            );

            standingTree.transform.rotation =
                Quaternion.Lerp(
                    startRotation,
                    fallenTree.transform.rotation,
                    t
                );

            standingTree.transform.position =
                Vector3.Lerp(
                    startPosition,
                    fallenTree.transform.position,
                    t
                );

            if (t >= 1f)
            {
                falling = false;

                standingTree.SetActive(false);
                fallenTree.SetActive(true);

                Invoke("ShowNewPath", 2f);
            }
        }
    }

    void ShowNewPath()
    {
        missionText.text =
            "That's okay! Let's try another path.";
    }
}