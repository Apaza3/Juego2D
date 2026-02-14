using UnityEngine;

public class PlayerController : MonoBehaviour 
{
    public float velocity = 18f; 
    private Rigidbody2D rb;

    void Start() 
    {
        // Esto busca el componente Rigidbody2D que añadiremos ahora
        rb = GetComponent<Rigidbody2D>();
    }

    void Update() 
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        // Movimiento horizontal puro para tu rectángulo
        rb.linearVelocity = new Vector2(moveInput * velocity, 0);
    }
}