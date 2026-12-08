using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private Transform healthBar;
    [SerializeField] private Transform fill;
    [SerializeField] private float barHeight = 0.8f;

    private int currentHealth;

    private void Awake() {

        currentHealth = maxHealth;
    
    }

    public void TakeDamage(int damage) {

        if(currentHealth <= 0) {
            return;
        }

        currentHealth = Mathf.Max(0,currentHealth-damage);

        if (currentHealth == 0) {
            Destroy(gameObject);
        }
    }

    private void LateUpdate() {

        if (healthBar == null || fill == null) {
            return;
        }

        healthBar.position = transform.position + Vector3.up * barHeight;
        healthBar.rotation = Quaternion.identity;

        float fraction = (float)currentHealth / maxHealth;

        fill.localScale = new Vector3(fraction,0.12f,1f);
        fill.localPosition = new Vector3((fraction - 1.0f) * 0.5f, 0.0f,0.0f);

    }

    public void SetWaveStrength(int wave){

        maxHealth += Mathf.Max(0,wave - 1);
        currentHealth = maxHealth;
    }
}
