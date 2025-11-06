using UnityEngine;

public class PiranhaJump : MonoBehaviour
{
    [Header("Salto")]
    public float jumpHeight = 2f;      // Altura máxima del salto
    public float jumpSpeed = 3f;       // Velocidad de subida y bajada
    public float waitTime = 2f;        // Tiempo entre saltos

    [Header("Daño al jugador")]
    public bool canDamage = true;

    private float startY;
    private bool goingUp = false;
    private float timer;

    private Animator anim;

    void Start()
    {
        startY = transform.position.y;
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Inicia el salto cuando pase el tiempo de espera
        if (!goingUp && timer >= waitTime)
        {
            goingUp = true;
            timer = 0f;
            if (anim) anim.SetTrigger("Jump");
        }

        // Movimiento de salto
        if (goingUp)
        {
            transform.position += Vector3.up * jumpSpeed * Time.deltaTime;

            // Cuando alcanza la altura máxima, empieza a bajar
            if (transform.position.y >= startY + jumpHeight)
            {
                goingUp = false;
                if (anim) anim.SetTrigger("Idle");
            }
        }
        else if (transform.position.y > startY)
        {
            // Baja de nuevo hasta la posición inicial
            transform.position -= Vector3.up * jumpSpeed * Time.deltaTime;
            if (transform.position.y < startY)
                transform.position = new Vector3(transform.position.x, startY, transform.position.z);
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (canDamage && col.CompareTag("Player"))
        {
            GameManager.Instance.LoseLife();
        }
    }
}
