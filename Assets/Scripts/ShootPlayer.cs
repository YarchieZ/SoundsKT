using UnityEngine;

public class ShootPlayer : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawn;
    [SerializeField] private float speed;
    private MovePlayer _movePlayer;

    private void Start()
    {
        _movePlayer = GetComponent<MovePlayer>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (_movePlayer.IsFlipped)
            {
                bulletSpawn.rotation = Quaternion.Euler(0, 0, 180);
            }
            else
            {
                bulletSpawn.rotation = Quaternion.Euler(0, 0, 0);
            }
            var bullet = Instantiate(bulletPrefab, bulletSpawn.position, bulletSpawn.rotation);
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
