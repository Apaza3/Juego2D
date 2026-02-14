using UnityEngine;

public class PlayerParry : MonoBehaviour {
    [Header("Ajustes de Parry")]
    public float parryRadius = 4.5f; 
    public LayerMask projectileLayer; 

    [Header("Sistema de Cooldown")]
    public float parryCooldown = 0.4f; // Medio segundo de espera
    private float nextParryTime = 0f; // Cuándo podrá volver a usarlo

    void Update() {
        // Solo entra si presiona espacio Y el tiempo actual es mayor o igual al permitido
        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= nextParryTime) {
            ExecuteParry();
            // Programamos el siguiente uso
            nextParryTime = Time.time + parryCooldown;
        }
    }

    void ExecuteParry() {
        Collider2D[] projectiles = Physics2D.OverlapCircleAll(transform.position, parryRadius, projectileLayer);
        
        foreach (Collider2D col in projectiles) {
            ProjectileBehavior proj = col.GetComponent<ProjectileBehavior>();
            if (proj != null && !proj.isParried) {
                proj.ReturnToSender(GameObject.FindWithTag("Enemy").transform);
            }
        }
        
        // Debug para que veas en consola si funcionó
        Debug.Log("Parry ejecutado. Próximo disponible en: " + parryCooldown + "s");
    }

    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, parryRadius);
    }
}