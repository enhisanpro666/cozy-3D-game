using UnityEngine;

public class BookSpawner : MonoBehaviour
{
    public GameObject bookPrefab;
    public Transform spawnPoint;

    void Start()
    {
        SpawnBook();
    }

    public void SpawnBook()
    {
        Instantiate(bookPrefab, spawnPoint.position, Quaternion.identity);
    }
}

