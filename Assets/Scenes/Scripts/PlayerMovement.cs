using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f;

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

        Vector2 movement = direction.normalized * moveSpeed * Time.deltaTime;
        transform.position += new Vector3(movement.x, movement.y, 0.0f);
    }
}
