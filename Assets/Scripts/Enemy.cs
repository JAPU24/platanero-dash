using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Animator anim;
    private bool isDead = false;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        // Si tiene animación de muerte, actívala
        if (anim != null)
            anim.SetTrigger("Die");

        // Desactiva colisiones
        GetComponent<Collider2D>().enabled = false;
        foreach (Transform child in transform)
        {
            Collider2D childCol = child.GetComponent<Collider2D>();
            if (childCol) childCol.enabled = false;
        }

        // Destruye al enemigo
        Destroy(gameObject, 0.4f);
    }
}
