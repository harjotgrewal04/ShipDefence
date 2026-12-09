using UnityEngine;

public class PlayerCannonballHit : MonoBehaviour
{
    private bool hasHitEnemy;
    public int Damage {get;set;} = 1;

    private void OnTriggerEnter2D(Collider2D other) {

        if(hasHitEnemy || !other.TryGetComponent(out EnemyHealth enemy)) {
            return;
        }

        hasHitEnemy = true;
        enemy.TakeDamage(Damage);
        Destroy(gameObject);

    }
}
