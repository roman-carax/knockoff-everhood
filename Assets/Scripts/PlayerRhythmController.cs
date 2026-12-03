using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRhythmController : MonoBehaviour
{
    public Transform[] lanePositions;
    public float moveSpeed = 15f;
    public int maxHealth = 3;
    public float jumpHeight = 1.5f;
    public float jumpDuration = 0.25f;
    public float heldMoveCooldown = 0.3f;
    public Sprite normalSprite;
    public Sprite jumpSprite;
    public SpriteRenderer spriteRenderer;

    public int currentLane = 0;
    public bool isJumping = false;

    private int currentHealth;
    private Vector3 targetPosition;
    private float jumpTimer = 0f;
    private float groundY;
    private Rigidbody rb;
    private float heldLeftTimer = 0f;
    private float heldRightTimer = 0f;
    private float currentY;
    private int laneSwitchesInAir = 0;
    private float fixedZ; // the player's Z plane, never changes

    void Start()
    {
        currentHealth = maxHealth;
        groundY = transform.position.y;
        currentY = groundY;
        fixedZ = transform.position.z;          // lock the player's Z where it starts
        targetPosition = lanePositions[currentLane].position;
        rb = GetComponent<Rigidbody>();
       
    }

    void Update()
    {
        HandleHorizontal();
        HandleJump();

        float targetX = lanePositions[currentLane].position.x;
        Vector3 flatTarget = new Vector3(targetX, currentY, fixedZ);
        transform.position = Vector3.MoveTowards(transform.position, flatTarget, moveSpeed * Time.deltaTime);
        // TEMP DEBUG — remove later

    }

    void HandleHorizontal()
    {
        bool leftPressed = Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame;
        bool rightPressed = Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame;
        bool leftHeld = Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed;
        bool rightHeld = Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed;

        if (leftPressed)
        {
            if (!isJumping || laneSwitchesInAir < 1)
            {
                MoveLane(-1);
                if (isJumping) laneSwitchesInAir++;
            }
            heldLeftTimer = 0f;
        }
        else if (leftHeld && !isJumping)
        {
            heldLeftTimer += Time.deltaTime;
            if (heldLeftTimer >= heldMoveCooldown)
            {
                MoveLane(-1);
                heldLeftTimer = 0f;
            }
        }
        else
        {
            heldLeftTimer = 0f;
        }

        if (rightPressed)
        {
            if (!isJumping || laneSwitchesInAir < 1)
            {
                MoveLane(1);
                if (isJumping) laneSwitchesInAir++;
            }
            heldRightTimer = 0f;
        }
        else if (rightHeld && !isJumping)
        {
            heldRightTimer += Time.deltaTime;
            if (heldRightTimer >= heldMoveCooldown)
            {
                MoveLane(1);
                heldRightTimer = 0f;
            }
        }
        else
        {
            heldRightTimer = 0f;
        }
    }

    void HandleJump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isJumping)
        {
            isJumping = true;
           
            jumpTimer = 0f;
            laneSwitchesInAir = 0;

            if (spriteRenderer != null && jumpSprite != null)
                spriteRenderer.sprite = jumpSprite;
        }

        if (isJumping)
        {
            jumpTimer += Time.deltaTime;
            float progress = jumpTimer / jumpDuration;

            float arc = Mathf.Pow(Mathf.Sin(progress * Mathf.PI), 0.4f);
            currentY = groundY + arc * jumpHeight;

            if (progress >= 1f)
            {
                isJumping = false;
                laneSwitchesInAir = 0;
                currentY = groundY;

                if (spriteRenderer != null && normalSprite != null)
                    spriteRenderer.sprite = normalSprite;
            }
        }
        else
        {
            currentY = groundY;
        }
    }

    void MoveLane(int direction)
    {
        int newLane = Mathf.Clamp(currentLane + direction, 0, lanePositions.Length - 1);
        if (newLane == currentLane) return;
        currentLane = newLane;
        targetPosition = lanePositions[currentLane].position;
    }

    public void TakeHit()
    {
        currentHealth--;
        Debug.Log("Hit! Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("Game Over!");
        }
    }
}