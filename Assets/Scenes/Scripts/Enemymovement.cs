using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemymovement : MonoBehaviour
{
 
 [SerializeField] private Transform targetBase;
 [SerializeField] private float moveSpeed = 2.0f;
 [SerializeField] private float stoppingDistance = 0.5f;
 [SerializeField] private float secondsBetweenShots = 2.0f;
 [SerializeField] private Transform enemyFirePoint;
 [SerializeField] private Rigidbody2D enemyCannonballPrefab;
 [SerializeField] private float cannonballSpeed = 5.0f;

 private Rigidbody2D body;
 private float nextShotTime;

 private void Awake() {

    body = GetComponent<Rigidbody2D>();

 }


 private void FixedUpdate() {
    if (targetBase == null) {
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0.0f;
        return;
    }

    Vector2 toBase = (Vector2)targetBase.position - body.position;
    float distance = toBase.magnitude;

    if (toBase.sqrMagnitude > 0.0001f) {
        float angle = Mathf.Atan2(toBase.y,toBase.x) * Mathf.Rad2Deg;
        body.MoveRotation(angle);
    }

    if (distance <= stoppingDistance + 0.01f) 
    {
        body.linearVelocity = Vector2.zero;

        if (Time.time >= nextShotTime && enemyFirePoint != null && enemyCannonballPrefab != null) {
            Vector2 toBaseFromCannon = targetBase.position - enemyFirePoint.position;

            Rigidbody2D cannonball = Instantiate(enemyCannonballPrefab, enemyFirePoint.position, Quaternion.identity);

            cannonball.linearVelocity = toBaseFromCannon.normalized * cannonballSpeed;

            Destroy(cannonball.gameObject, 3.0f);

            nextShotTime = Time.time + secondsBetweenShots;
        }
        return;
    }
        float speed = Mathf.Min(moveSpeed,(distance - stoppingDistance) / Time.fixedDeltaTime);
        body.linearVelocity = (toBase / distance) * speed; 
 }

 public void SetTarget(Transform newTarget){
    
    targetBase = newTarget;
    
 }
}
