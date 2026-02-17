using UnityEngine;

public class GuideBossAI : MonoBehaviour
{
    public bool isBossActive = false;
    public float health = 100f;
    public float shield = 100f;
    public float speed = 5f;
    public GameObject projectilePrefab;
    public Transform player;

    public void ActivateBoss()
    {
        isBossActive = true;
        // Aquí puedes añadir un sonido de grito o efecto visual
    }

    void Update()
    {
        if (!isBossActive) return;

        // MOVIMIENTO: Flotar de izquierda a derecha sobre el jugador
        float newX = Mathf.PingPong(Time.time * speed, 20f) - 10f;
        transform.position = new Vector3(newX, 20f, 0);

        // ATAQUE: Disparar cada cierto tiempo
        if (Time.time % 3f < 0.01f) // Dispara cada 3 segundos
        {
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        Vector2 dir = (player.position - transform.position).normalized;
        proj.GetComponent<Rigidbody2D>().linearVelocity = dir * 12f;
    }
}