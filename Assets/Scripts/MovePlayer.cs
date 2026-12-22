using UnityEngine;

public class MovePlayer : MonoBehaviour
{
    [SerializeField] private float speed;
    private Rigidbody2D _rb;

    public bool IsFlipped {get; private set;}
    
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(speed * Input.GetAxis("Horizontal"), _rb.linearVelocity.y);
        if (Input.GetAxis("Horizontal") > 0)
        {
            IsFlipped = true;
        }
        else
        {
            IsFlipped = false;
        }
    }
}
