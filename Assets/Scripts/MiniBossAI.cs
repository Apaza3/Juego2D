using UnityEngine;

public class MiniBossAI : MonoBehaviour
{
    [Header("Estado del Combate")]
    public bool isCombatActive = false;
    public bool isDefeated = false;

    [Header("Ajustes de Movimiento")]
    public float moveSpeed = 5f;
    public float moveRange = 10f;
    private Vector3 startPosition;

    [Header("Ajustes de Ataque")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public Transform player;
    public float fireRate = 2f;
    private float nextFire;

    void Start() {
        startPosition = transform.position;
    }

    void Update()
    {
        if (isDefeated) return; // Si perdió, no hace nada más aquí

        if (!isCombatActive) return;

        // MOVIMIENTO: Oscilación horizontal (PingPong)
        float newX = startPosition.x + Mathf.PingPong(Time.time * moveSpeed, moveRange * 2) - moveRange;
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);

        // ATAQUE CONTINUO
        if (Time.time > nextFire)
        {
            Shoot();
            nextFire = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (firePoint == null || projectilePrefab == null) return;
        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Vector2 dir = (player.position - firePoint.position).normalized;
        Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = dir * 15f;
    }

    public GameObject ShootTutorialProjectile()
    {
        GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Vector2 dir = (player.position - firePoint.position).normalized;
        Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = dir * 10f;
        return proj;
    }

    // SECUENCIA FINAL: Detenerse y centrarse
    public void StopAndCenter()
    {
        isCombatActive = false;
        isDefeated = true;
        transform.position = new Vector3(0, startPosition.y, 0); // Vuelve al centro horizontal
    }

    public void MoveSlightlyDown()
    {
        transform.position += Vector3.down * 5f; // Baja un poco para cerrar el tutorial
    }
}