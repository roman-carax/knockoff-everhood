using UnityEngine;

public class HitLinePulse : MonoBehaviour
{
    [Tooltip("The renderer of the hit line (auto-grabbed if left empty).")]
    public Renderer lineRenderer;

    [Tooltip("Base emission intensity when idle.")]
    public float baseIntensity = 1.5f;
    [Tooltip("Peak emission intensity at the moment of a hit.")]
    public float pulseIntensity = 6f;
    [Tooltip("How fast the pulse fades back to base (higher = quicker).")]
    public float fadeSpeed = 6f;

    [Tooltip("Idle color of the line.")]
    public Color idleColor = Color.cyan;
    [Tooltip("Flash color when an obstacle passes.")]
    public Color hitColor = Color.white;

    private Material mat;
    private float currentPulse = 0f; // 0 = idle, 1 = full flash
    private static readonly int EmissionColorID = Shader.PropertyToID("_EmissionColor");

    void Start()
    {
        if (lineRenderer == null) lineRenderer = GetComponent<Renderer>();
        // Use the instanced material so we don't edit the shared asset.
        mat = lineRenderer.material;
        mat.EnableKeyword("_EMISSION");
        ApplyEmission();
    }

    void Update()
    {
        if (currentPulse > 0f)
        {
            currentPulse -= Time.deltaTime * fadeSpeed;
            if (currentPulse < 0f) currentPulse = 0f;
            ApplyEmission();
        }
    }

    // Call this whenever an obstacle crosses the line.
    public void Pulse()
    {
        currentPulse = 1f;
        ApplyEmission();
    }

    void ApplyEmission()
    {
        Color c = Color.Lerp(idleColor, hitColor, currentPulse);
        float intensity = Mathf.Lerp(baseIntensity, pulseIntensity, currentPulse);
        mat.SetColor(EmissionColorID, c * intensity);
    }
}