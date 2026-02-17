using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthSystem : MonoBehaviour
{
    public float maxHealth = 100f, maxShield = 100f;
    public float currentHealth, currentShield;
    public Image healthBar, shieldBar;
    public TextMeshProUGUI healthText;

    private DialogueManager dialogue;
    private bool stage2Triggered = false;

    void Start() {
        currentHealth = maxHealth;
        currentShield = gameObject.CompareTag("Player") ? maxShield : 0;
        dialogue = FindObjectOfType<DialogueManager>();
        UpdateUI();
    }

    public void TakeDamage(float dmg) {
        if (gameObject.CompareTag("Player") && currentShield > 0) {
            currentShield -= dmg;
            if (currentShield < 0) { currentHealth += currentShield; currentShield = 0; }
        } else { currentHealth -= dmg; }

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateUI();

        if (gameObject.CompareTag("Enemy")) {
            if (currentHealth <= maxHealth * 0.5f && !stage2Triggered) {
                stage2Triggered = true;
                GetComponent<MiniBossAI>().fireRate *= 0.5f;
                dialogue.TriggerSpecificElement(27);
            }
            if (currentHealth <= 0) {
                ClearProjectiles(); // <--- Limpieza total
                dialogue.OnBossDefeated();
            }
        }
    }

    void ClearProjectiles() {
        // Busca todos los objetos que tengan el script de proyectil y los borra
        ProjectileBehavior[] projectiles = FindObjectsByType<ProjectileBehavior>(FindObjectsSortMode.None);
        foreach (ProjectileBehavior p in projectiles) {
            Destroy(p.gameObject);
        }
    }

    void UpdateUI() {
        if (healthBar) healthBar.fillAmount = currentHealth / maxHealth;
        if (shieldBar) shieldBar.fillAmount = currentShield / maxShield;
        if (healthText) healthText.text = "HP: " + Mathf.CeilToInt(currentHealth);
    }
}