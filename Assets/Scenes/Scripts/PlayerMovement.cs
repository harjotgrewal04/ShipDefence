using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float acceleration = 12.0f;
    [SerializeField] private float turnSpeed = 360.0f;
    [SerializeField] private SpriteRenderer wakeRenderer;

    private Vector2 velocity;

    private void Update() {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) {
            return;
        }

        Vector2 direction = Vector2.zero;

        if (keyboard.wKey.isPressed) {direction.y += 1.0f;}
        if (keyboard.sKey.isPressed) {direction.y -= 1.0f;}
        if (keyboard.aKey.isPressed) {direction.x -= 1.0f;}
        if (keyboard.dKey.isPressed) {direction.x += 1.0f;}

        Vector2 targetVelocity = direction.normalized *  moveSpeed;

        velocity = Vector2.MoveTowards(velocity,targetVelocity,acceleration * Time.deltaTime);

        transform.position += new Vector3(velocity.x, velocity.y, 0.0f) * Time.deltaTime;

        if (wakeRenderer != null) {
            float speedFraction = Mathf.Clamp01(velocity.magnitude / Mathf.Max(moveSpeed,0.01f));

            Color wakeColor = wakeRenderer.color;
            wakeColor.a = speedFraction * 0.55f;
            wakeRenderer.color = wakeColor;
        }

        if (direction == Vector2.zero) {
            return;
        }

        float targetAngle = Mathf.Atan2(direction.y,direction.x) * Mathf.Rad2Deg;

        float angle = Mathf.MoveTowardsAngle(transform.eulerAngles.z,targetAngle,turnSpeed * Time.deltaTime);

        transform.rotation = Quaternion.Euler(0.0f,0.0f,angle);

    }
}
