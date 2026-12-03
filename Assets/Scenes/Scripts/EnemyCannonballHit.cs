using UnityEngine;

public class EnemyCannonballHit : MonoBehaviour
{
  private bool hasHitBase;

  private void OnTriggerEnter2D(Collider2D other) {
    if (hasHitBase || !other.TryGetComponent(out BaseStats baseStats)) {
        return;
    }
    hasHitBase = true;
    baseStats.removeHealth();
    Destroy(gameObject);
  }
}
