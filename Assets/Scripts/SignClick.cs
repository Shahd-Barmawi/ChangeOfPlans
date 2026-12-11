using UnityEngine;

public class SignClick : MonoBehaviour
{
    public GameObject hintText;

    void OnMouseDown()
    {
        hintText.SetActive(true);
    }
}