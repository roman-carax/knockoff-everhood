using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float pixelsPerUnit = 16f;
    public float stepInterval = 1f;

    private float stepSize;
    private float timer;
    private Rigidbody2D rb;

    void Start()
    {
        stepSize = 1f;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < stepInterval) return;

        Vector2 dir = Vector2.zero;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) dir.x = 1;
        else if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) dir.x = -1;

        if (dir.x == 0)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) dir.y = 1;
            else if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) dir.y = -1;
        }

        if (dir != Vector2.zero)
        {
            rb.MovePosition(rb.position + dir * stepSize);
            timer = 0f;
        }
    }
}