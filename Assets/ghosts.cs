using UnityEngine;

public class Ghost : MonoBehaviour
{
    public float speed = 3f;
    public int hp = 3;
    public Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        transform.LookAt(player);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Magic"))
        {
            Destroy(other.gameObject); 
            hp -= 1; 

            if (hp <= 0)
            {
                Destroy(gameObject); 
            }
        }
    }
}