using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float speed = 8f;
    public bool isHigh = false;
    public float hitLineZ = -3f; // match playerHitZ

    private static HitLinePulse hitLine;
    private bool pulsed = false;
    private bool hasHit = false; // prevent double-processing

    void Start()
    {
        if (hitLine == null)
            hitLine = Object.FindFirstObjectByType<HitLinePulse>();
    }

    void Update()
    {
        
        
        transform.position += Vector3.back * speed * Time.deltaTime;

        if (!pulsed && transform.position.z <= hitLineZ)
        {
            pulsed = true;
            if (hitLine != null) hitLine.Pulse();
        }

        if (transform.position.z < -5f)
            Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;
        if (!other.CompareTag("Player")) return;

        PlayerRhythmController player = other.GetComponent<PlayerRhythmController>();

        // Dodged: low obstacle while the player is jumping = safe, no damage.
        if (!isHigh && player != null && player.isJumping)
        {
            hasHit = true;
            Destroy(gameObject);
            return;
        }

        // Otherwise it's a hit.
        HealthSystem health = Object.FindFirstObjectByType<HealthSystem>();
        if (health != null)
            health.TakeDamage();

        hasHit = true;
        Destroy(gameObject);
    }
}