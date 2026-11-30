using UnityEngine;

public class ProjectileRotate : MonoBehaviour
{
    public float rotationSpeed = 30f;
    
    void Start(){
    }
    
    void Update()
    {
        // Rotate the black hole sprite
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
}