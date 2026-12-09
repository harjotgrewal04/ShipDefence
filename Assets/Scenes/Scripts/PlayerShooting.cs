using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
   [SerializeField] private GameObject cannonballPrefab;

   [SerializeField] private float cannonballSpeed = 15.0f;

   [SerializeField] private Transform firePoint;

   public int CannonDamage {get;private set;} = 1;

   public void UpgradeCannonDamage() {
    CannonDamage++;
   }

   private void Update() {
    Keyboard keyboard = Keyboard.current;

    if (keyboard == null || !keyboard.spaceKey.wasPressedThisFrame) {
        return;
    }

    Vector3 spawnPosition = transform.position + Vector3.up * 0.5f;

    GameObject cannonball = Instantiate(cannonballPrefab,firePoint.position,Quaternion.identity);
    cannonball.GetComponent<PlayerCannonballHit>().Damage = CannonDamage;

    cannonball.GetComponent<Rigidbody2D>().linearVelocity = (Vector2)firePoint.right * cannonballSpeed;

    Destroy(cannonball,3.0f);

   }

}
