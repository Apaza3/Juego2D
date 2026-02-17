using UnityEngine;

public class PlayerParry : MonoBehaviour
{
    public bool canParry = false;
    public float parryRadius = 4.5f;
    public LayerMask projectileLayer;
    public Transform enemyTarget;

    void Update()
    {
        // El parry manual con espacio se desactiva si el DialogueManager lo indica
        // Pero el Dash siempre podrá llamar a la función ExecuteParry()
    }

    public void ExecuteParry() // AHORA ES PÚBLICA
    {
        Collider2D[] projectiles = Physics2D.OverlapCircleAll(transform.position, parryRadius, projectileLayer);
        foreach (Collider2D col in projectiles)
        {
            ProjectileBehavior proj = col.GetComponent<ProjectileBehavior>();
            if (proj != null) proj.ReturnToSender(enemyTarget);
        }
    }
}