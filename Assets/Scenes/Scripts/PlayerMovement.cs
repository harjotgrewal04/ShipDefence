using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float acceleration = 12.0f;
    [SerializeField] private float turnSpeed = 360.0f;
    [SerializeField] private SpriteRenderer wakeRenderer;

    private Vector2 velocity;
    private Rigidbody2D body;
    private Vector2 direction;

    private void Awake() {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update() {

        direction = Vector2.zero;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) {
            return;
        }


        if (keyboard.wKey.isPressed) {direction.y += 1.0f;}
        if (keyboard.sKey.isPressed) {direction.y -= 1.0f;}
        if (keyboard.aKey.isPressed) {direction.x -= 1.0f;}
        if (keyboard.dKey.isPressed) {direction.x += 1.0f;}
    }

    private void FixedUpdate() {

        Vector2 currentVelocity = body.linearVelocity;
        Vector2 targetVelocity = direction.normalized *  moveSpeed;

        body.linearVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);

        if (wakeRenderer != null) {
            float speedFraction = Mathf.Clamp01(velocity.magnitude / Mathf.Max(moveSpeed,0.01f));

            Color wakeColor = wakeRenderer.color;
            wakeColor.a = speedFraction * 0.55f;
            wakeRenderer.color = wakeColor;
        }

        if (direction == Vector2.zero) {

            body.angularVelocity = 0.0f;
            return;

        }

        float targetAngle = Mathf.Atan2(direction.y,direction.x) * Mathf.Rad2Deg;
        float angle = Mathf.MoveTowardsAngle(body.rotation,targetAngle,turnSpeed * Time.deltaTime);

        body.MoveRotation(angle);
    }
}
