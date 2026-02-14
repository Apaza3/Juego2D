using UnityEngine;

public class BossShooting : MonoBehaviour 
{
    public GameObject projectilePrefab; // Arrastra aquí tu Prefab del proyectil
    public Transform playerTransform;   // Arrastra aquí a tu objeto "player"
    public float bulletSpeed = 8f;
    public float fireRate = 2f;

    void Start() {
        InvokeRepeating("FireProjectile", 1f, fireRate);
    }

    void FireProjectile() {
        if (playerTransform == null) return;

        // Calculamos la dirección inicial hacia donde ESTÁ el jugador ahora
        Vector2 direction = (playerTransform.position - transform.position).normalized;

        // Creamos el proyectil
        GameObject bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        
        // Le damos la velocidad inicial
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * bulletSpeed;
    }
}