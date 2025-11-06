using UnityEngine;

public class EnemyHeadBoss : MonoBehaviour
{
    public BossCacique boss;
    public float bounceForce = 12f;

    void Reset()
    {
        if (boss == null) boss = GetComponentInParent<BossCacique>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (boss != null)
            {
                boss.TakeDamage(1);
            }

            var rb = other.GetComponent<Rigidbody2D>();
            if (rb)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
                rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
            }
        }
    }
}
