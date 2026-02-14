using UnityEngine;

public class ProjectileBehavior : MonoBehaviour {
    public bool isParried = false;
    private Transform target;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    [Header("Ajustes de Velocidad")]
    public float alliedSpeed = 35f;      
    
    [Header("Ajustes de Curvatura (Grados por segundo)")]
    public float maxRotationSpeed = 90f; // Cuántos grados puede girar por segundo

    void Awake() {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void ReturnToSender(Transform bossTransform) {
        isParried = true;
        target = bossTransform;
        sr.color = Color.cyan; 
        
        // Impulso inicial hacia el jefe
        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = direction * alliedSpeed;
    }

    void FixedUpdate() {
        if (isParried && target != null) {
            // 1. Calculamos la dirección hacia la que QUEREMOS ir
            Vector2 desiredDirection = ((Vector2)target.position - rb.position).normalized;

            // 2. Usamos RotateTowards para limitar cuánto puede girar el vector en este frame
            // Esto evita que el proyectil dé giros en U imposibles
            float step = maxRotationSpeed * Time.fixedDeltaTime;
            Vector2 newDirection = Vector3.RotateTowards(rb.linearVelocity.normalized, desiredDirection, step * Mathf.Deg2Rad, 0.0f);

            // 3. Aplicamos la nueva dirección manteniendo la velocidad constante
            rb.linearVelocity = newDirection * alliedSpeed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (!isParried && collision.gameObject.CompareTag("Player")) {
            Destroy(gameObject);
        }
        else if (isParried && collision.gameObject.CompareTag("Enemy")) {
            Destroy(gameObject);
        }
    }

    private void OnBecameInvisible() => Destroy(gameObject);
}