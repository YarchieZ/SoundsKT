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
            Enemy enemy = collision.GetComponent<Enemy>();
            enemy.DeathSound();
            BoxCollider2D collider = collision.GetComponent<BoxCollider2D>();
            collider.enabled = false;
            Destroy(collision.gameObject, 1f);
            Destroy(gameObject);
        }
    }
}
