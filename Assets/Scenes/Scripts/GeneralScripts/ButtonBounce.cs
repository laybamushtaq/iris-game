using UnityEngine;

public class ButtonBounce : MonoBehaviour
{
    public float bounceDistance = 50f;
    public float leftSpeed = 50f;
    public float rightSpeed = 100f;

    private RectTransform rectTransform;
    private Vector2 startPosition;
    private bool movingRight = true;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        startPosition = rectTransform.anchoredPosition;
    }

    void Update()
    {
        float speed = movingRight ? rightSpeed : leftSpeed;
        float move = speed * Time.deltaTime * (movingRight ? 1 : -1);

        Vector2 newPos = rectTransform.anchoredPosition + new Vector2(move, 0);

        if (movingRight && newPos.x >= startPosition.x + bounceDistance)
        {
            newPos.x = startPosition.x + bounceDistance;
            movingRight = false;
        }
        else if (!movingRight && newPos.x <= startPosition.x - bounceDistance)
        {
            newPos.x = startPosition.x - bounceDistance;
            movingRight = true;
        }

        rectTransform.anchoredPosition = newPos;
    }
}