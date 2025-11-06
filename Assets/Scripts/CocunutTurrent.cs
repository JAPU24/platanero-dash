using UnityEngine;

public class CoconutTurret : MonoBehaviour
{
    public Transform firePoint;             // punto de salida del coco
    public CoconutProjectile projectilePrefab; // referencia al prefab del proyectil

    public float range = 10f;
    public float fireRate = 1.2f;
    public bool onlyHorizontal = true;

    Transform player;
    float nextShot;

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }

    void Update()
    {
        if (!player) return;

        Vector2 delta = player.position - transform.position;
        if (onlyHorizontal && Mathf.Abs(delta.y) > 2f) return;

        // si está dentro del rango y toca disparar
        if (delta.magnitude <= range && Time.time >= nextShot)
        {
            Shoot(delta);
            nextShot = Time.time + fireRate;
        }

        // girar sprite hacia el jugador
        if (delta.x != 0)
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Sign(delta.x) * Mathf.Abs(s.x);
            transform.localScale = s;
        }
    }

    void Shoot(Vector2 toPlayer)
    {
        var proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        proj.Init(toPlayer);
        // si tienes sonido:
        // GetComponent<AudioSource>()?.Play();
    }
}
