using UnityEngine;

public class MiniBossAI : MonoBehaviour 
{
    public float speed = 3f;
    public float range = 20f; 
    public GameObject bulletPrefab;
    public Transform player;
    public float fireRate = 2f;

    private Vector2 startPos;

    void Start() {
        startPos = transform.position;
        // Lanzamos el bucle de disparo
        InvokeRepeating("ShootAtPlayer", 1f, fireRate);
    }

    void Update() {
        // Movimiento lateral
        float newX = startPos.x + Mathf.Sin(Time.time * speed) * range;
        transform.position = new Vector2(newX, startPos.y);
    }

    void ShootAtPlayer() {
        if (player == null || bulletPrefab == null) return;
        
        Vector2 targetDir = (player.position - transform.position).normalized;
        
        // CORRECCIÓN: Spawn un poco más abajo (Vector3.down * 1.2f) 
        // para que no choque con el propio jefe al nacer.
        Vector3 spawnPos = transform.position + Vector3.down * 1.2f;
        
        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        
        if(rb != null) {
            rb.linearVelocity = targetDir * 25f;
        }
        
        Debug.Log("¡Fuego! Proyectil lanzado hacia el jugador.");
    }
}