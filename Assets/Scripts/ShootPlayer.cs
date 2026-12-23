using UnityEngine;

public class ShootPlayer : MonoBehaviour
{
    [SerializeField] private PauseScript pauseScript;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawn;
    [SerializeField] private float speed;
    [SerializeField] private AudioClip audioClip;
    private AudioSource _audioSource;
    private MovePlayer _movePlayer;

    private void Start()
    {
        _movePlayer = GetComponent<MovePlayer>();
        _audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !pauseScript.IsPaused)
        {
            if (_movePlayer.IsFlipped)
            {
                bulletSpawn.rotation = Quaternion.Euler(0, 0, 180);
                _audioSource.panStereo = 1;
            }
            else
            {
                bulletSpawn.rotation = Quaternion.Euler(0, 0, 0);
                _audioSource.panStereo = -1;
            }
            var bullet = Instantiate(bulletPrefab, bulletSpawn.position, bulletSpawn.rotation);
            _audioSource.PlayOneShot(audioClip);
            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if (_movePlayer.IsFlipped)
            {
                rb.AddForce(new Vector2(speed, 0));
            }
            else
            {
                rb.AddForce(new Vector2(speed * -1, 0));
            }
        }
    }
}
