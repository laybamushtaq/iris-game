using UnityEngine;

public class TimeTravelAbility : MonoBehaviour
{
    // The amount to move the player up or down
    public float timeTravelOffset = 169.6f;

    // The Y position threshold to decide the direction
    private float yThreshold = -50f;

    void Update()
    {
        // Trigger the time travel when pressing a button (e.g., the "T" key)
        if (Input.GetKeyDown(KeyCode.T))
        {
            TimeTravel();
        }
    }

    void TimeTravel()
    {
        // Check the player's current Y position
        Vector3 currentPosition = transform.position;

        // If the player is above y = -50, teleport them down by 103
        if (currentPosition.y > yThreshold)
        {
            currentPosition.y -= timeTravelOffset;
        }
        // If the player is below y = -50, teleport them up by 103
        else
        {
            currentPosition.y += timeTravelOffset;
        }

        // Teleport the player to the new position
        transform.position = currentPosition;
    }
}
