using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject[] characterPrefabs;

    void Start()
    {
        int index = PlayerPrefs.GetInt("SelectedCharacter", 0);
        Instantiate(characterPrefabs[index], transform.position, Quaternion.identity);
    }
}