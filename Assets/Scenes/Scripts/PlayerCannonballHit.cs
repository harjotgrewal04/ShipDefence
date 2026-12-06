using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private bool hasHitEnemy;

    private void OnTriggerEnter2D(Collider2D other) {

        if(hasHitEnemy || !other.TryGetComponent(out EnemyHealth enemy)) {
            return;
        }

        hasHitEnemy = true;
        enemy.TakeDamage(1);
        Destroy(gameObject);

    }
}
