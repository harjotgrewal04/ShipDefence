using UnityEngine;

public class Enemymovement : MonoBehaviour
{
 
 [SerializeField] private Transform targetBase;
 [SerializeField] private float moveSpeed = 2.0f;
 [SerializeField] private float stoppingDistance = 0.5f;
 [SerializeField] private float secondsBetweenShots = 2.0f;
 [SerializeField] private Transform enemyFirePoint;
 [SerializeField] private Rigidbody2D enemyCannonballPrefab;
 [SerializeField] private float cannonballSpeed = 5.0f;
 private float nextShotTime;

 private void Update() {
    if (targetBase == null) {
        return;
    }

    Vector2 toBase = targetBase.position - transform.position;
    float distance = toBase.magnitude;

    if (distance <= stoppingDistance + 0.01f) {
        if (Time.time >= nextShotTime) {
            Vector2 toBaseFromCannon = targetBase.position - enemyFirePoint.position;

            Rigidbody2D cannonball = Instantiate(enemyCannonballPrefab, enemyFirePoint.position, Quaternion.identity);

            cannonball.linearVelocity = toBaseFromCannon.normalized * cannonballSpeed;

            Destroy(cannonball.gameObject, 3.0f);
            nextShotTime = Time.time + secondsBetweenShots;
        }
        return;
    }

    float angle = Mathf.Atan2(toBase.y,toBase.x) * Mathf.Rad2Deg;
    transform.rotation = Quaternion.Euler(0.0f,0.0f,angle);

    Vector2 direction = toBase/distance;
    float step = Mathf.Min(moveSpeed * Time.deltaTime, distance - stoppingDistance);
    transform.position += new Vector3(direction.x,direction.y,0.0f)  * step;
 }
}
