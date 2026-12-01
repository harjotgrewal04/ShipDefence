using UnityEngine;

public class Enemymovement : MonoBehaviour
{
 
 [SerializeField] private Transform targetBase;
 [SerializeField] private float moveSpeed = 2.0f;
 [SerializeField] private float stoppingDistance = 0.5f;

 private void Update() {
    if (targetBase == null) {
        return;
    }

    Vector2 toBase = targetBase.position - transform.position;
    float distance = toBase.magnitude;

    if (distance <= stoppingDistance) {
        return;
    }

    float angle = Mathf.Atan2(toBase.y,toBase.x) * Mathf.Rad2Deg;
    transform.rotation = Quaternion.Euler(0.0f,0.0f,angle);

    Vector2 direction = toBase/distance;
    float step = Mathf.Min(moveSpeed * Time.deltaTime, distance - stoppingDistance);
    transform.position += new Vector3(direction.x,direction.y,0.0f)  * step;
 }
}
