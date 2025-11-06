using UnityEngine;

public class RollingSaw : MonoBehaviour
{
    [Header("Movimiento")]
    public float startSpeed = 6f;         // Velocidad inicial
    public float maxAngularVel = 300f;    // Rotación visual
    public float lifeAfterFallY = -25f;   // Se destruye si cae del mapa

    private Rigidbody2D rb;
    private float direction = 1f;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    void Start()
    {
        // Dirección inicial basada en la escala del objeto
        direction = transform.localScale.x >= 0 ? 1f : -1f;
        rb.linearVelocity = new Vector2(startSpeed * direction, rb.linearVelocity.y);
        rb.angularVelocity = -maxAngularVel * direction;
    }

    void Update()
    {
        // Si cae fuera del mapa, se destruye
        if (transform.position.y < lifeAfterFallY)
            Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // Daña al jugador
        if (col.collider.CompareTag("Player"))
        {
            GameManager.Instance.LoseLife();
        }

        // Si choca contra pared o stopper, invierte dirección
        if (col.collider.CompareTag("Ground") || col.collider.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            direction *= -1f;
            rb.linearVelocity = new Vector2(startSpeed * direction, rb.linearVelocity.y);
            rb.angularVelocity = -maxAngularVel * direction;
        }
    }
}
