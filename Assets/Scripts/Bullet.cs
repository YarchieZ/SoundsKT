using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnEnable()
    {
        Destroy(gameObject, 7f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
