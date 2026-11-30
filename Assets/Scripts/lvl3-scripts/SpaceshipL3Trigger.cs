using UnityEngine;

public class SpaceshipL3Trigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            EnemyDrone[] allBirds = FindObjectsOfType<EnemyDrone>();
            foreach (EnemyDrone bird in allBirds)
            {
                bird.enabled = false; // Stop birds completely
            }

            EnemyBulletL3[] bullets = FindObjectsOfType<EnemyBulletL3>();
            foreach (EnemyBulletL3 bullet in bullets)
            {
                Destroy(bullet.gameObject); // Optional: clear bullets
            }

            // Optional: load next level, play win effect, etc.
            Debug.Log("Player escaped!");
        }
    }
}