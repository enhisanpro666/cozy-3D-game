using UnityEngine;

public class MagicShoot : MonoBehaviour
{
    public GameObject magicPrefab; 
    public float speed = 20f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            GameObject ball = Instantiate(magicPrefab, transform.position + transform.forward, transform.rotation);
            ball.GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
            Destroy(ball, 3f); 
        }
    }
}
