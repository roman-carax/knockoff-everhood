using UnityEngine;
using UnityEngine.UIElements;

public class Wobble : MonoBehaviour
{
    public float wobbleAmount = 15f; // degrees
    public float wobbleSpeed = 2f;

    private float startRotation;

    void Start()
    {
        startRotation = transform.rotation.eulerAngles.z;
    }

    void Update()
    {
        float angle = Mathf.Sin(Time.time * wobbleSpeed) * wobbleAmount;
        
        transform.rotation = Quaternion.Euler(0, 0, startRotation + angle);
    }
}
