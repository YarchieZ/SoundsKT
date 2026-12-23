using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private AudioSource audioSource;
    private Transform player;
    private ChangeVolume _volumeScript;

    private void Start()
    {
        _volumeScript = FindAnyObjectByType<ChangeVolume>();
        Debug.Log(_volumeScript);
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (player.position.x > transform.position.x)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }
        else
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
        }
    }

    public void DeathSound()
    {
        audioSource.volume = _volumeScript.SavedVolume;
        audioSource.Play();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            playerHealth.DamagePlayer();
            Destroy(gameObject);
        }
        
    }
}
