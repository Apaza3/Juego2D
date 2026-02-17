using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public bool canMove = false;
    public float velocity = 18f;
    private Rigidbody2D rb;

    [Header("Ajustes del Dash")]
    public float dashForce = 40f;
    public float dashDuration = 0.25f;
    private bool isDashing = false;
    public PlayerParry parryScript;

    void Start() => rb = GetComponent<Rigidbody2D>();

    void Update()
    {
        if (!canMove || isDashing) return;

        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * velocity, rb.linearVelocity.y);

        // LÓGICA DE ESPACIO (Doble función)
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (Mathf.Abs(moveInput) > 0.1f) {
                // Si te mueves: DASH ACROBÁTICO
                StartCoroutine(PerformAcrobaticDash(moveInput));
            } else {
                // Si estás quieto: PARRY NORMAL
                parryScript.ExecuteParry();
            }
        }
    }

    IEnumerator PerformAcrobaticDash(float dir)
    {
        isDashing = true;
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0;

        parryScript.ExecuteParry(); // Parry automático al girar
        rb.linearVelocity = new Vector2(dir * dashForce, 0);

        float elapsed = 0;
        Quaternion startRot = transform.rotation;
        Quaternion endRot = transform.rotation * Quaternion.Euler(0, 0, 180 * -dir);

        while (elapsed < dashDuration) {
            transform.rotation = Quaternion.Lerp(startRot, endRot, elapsed / dashDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.rotation = endRot;
        rb.gravityScale = originalGravity;
        isDashing = false;
    }
}