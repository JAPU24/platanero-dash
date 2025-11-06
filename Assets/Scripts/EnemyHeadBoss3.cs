using UnityEngine;

public class EnemyHeadBoss3 : MonoBehaviour
{
    public BossMedusa boss; // referencia al script del boss
    public float bounceForce = 12f;

    void Reset()
    {
        if (boss == null) boss = GetComponentInParent<BossMedusa>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (boss != null)
                boss.TakeDamage(GameManager.Instance.playerDamage);

            var rb = other.GetComponent<Rigidbody2D>();
            if (rb)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
                rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
            }
        }
    }
}
