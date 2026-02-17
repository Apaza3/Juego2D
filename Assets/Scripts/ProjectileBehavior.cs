using UnityEngine;

public class ProjectileBehavior : MonoBehaviour {
    public bool isParried = false;
    private Transform target;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    
    [Header("Ajustes de Curvatura")]
    public float speed = 35f;
    public float rotateSpeed = 5f; // Fuerza de la curva

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0;
    }

    public void ReturnToSender(Transform bossTransform) {
        isParried = true;
        target = bossTransform;
        sr.color = Color.cyan;
    }

    void FixedUpdate() {
        if (isParried && target != null) {
            // Lógica Semi-Teledirigida: Calculamos la dirección actual al objetivo
            Vector2 direction = (Vector2)target.position - rb.position;
            direction.Normalize();

            // Calculamos el giro (cross product) para orientar el proyectil gradualmente
            float rotateAmount = Vector3.Cross(direction, transform.up).z;
            rb.angularVelocity = -rotateAmount * rotateSpeed * 200f;

            // Aplicamos la velocidad en la nueva dirección
            rb.linearVelocity = transform.up * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
        if (!isParried && other.CompareTag("Player")) {
            other.GetComponent<HealthSystem>()?.TakeDamage(20);
            Destroy(gameObject);
            Time.timeScale = 1; 
        }
        else if (isParried && other.CompareTag("Enemy")) {
            other.GetComponent<HealthSystem>()?.TakeDamage(25);
            Destroy(gameObject);
        }
    }

    private void OnBecameInvisible() => Destroy(gameObject);
}