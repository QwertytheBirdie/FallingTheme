using UnityEngine;

public class Spike : MonoBehaviour
{
    private void Start()
    {
        Destroy(gameObject, 7f);

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player Died");
            Destroy(collision.gameObject); // Or trigger game over
        }
    }
}
