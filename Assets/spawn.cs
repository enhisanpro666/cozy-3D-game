using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject ghostPrefab;
    public Transform[] points;
    float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 3f)
        {
            int i = Random.Range(0, points.Length);
            Instantiate(ghostPrefab, points[i].position, Quaternion.identity);
            timer = 0f;
        }
    }
}