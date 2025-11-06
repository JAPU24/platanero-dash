using UnityEngine;

public class CoconutProjectile : MonoBehaviour
{
    public float speed = 8f;
    public float lifeTime = 4f;

    Vector2 dir;
    Rigidbody2D rb;

    public void Init(Vector2 direction)
    {
        dir = direction.normalized;
    }

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    void Start()
    {
        rb.linearVelocity = dir * speed;
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.LoseLife();
            Destroy(gameObject);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
