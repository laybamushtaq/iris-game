using UnityEngine;

public class StarWarsIntroScroll : MonoBehaviour
{
    public float scrollSpeed = 5f;

    void Update()
    {
        transform.Translate(Vector3.up * scrollSpeed * Time.deltaTime, Space.Self);
    }
}