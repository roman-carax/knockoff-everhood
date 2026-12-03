using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Camera cam;
    public float tiltOffset = 10f;
    public PlayerRhythmController playerController;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        // lock Y so vertical movement doesn't tilt the sprite
        Vector3 lookDir = cam.transform.rotation * Vector3.forward;
        lookDir.y = 0;
        transform.rotation = Quaternion.LookRotation(lookDir, Vector3.up);

        if (playerController != null)
        {
            if (playerController.currentLane <= 1)
                transform.Rotate(0, -tiltOffset, 0);
            else
                transform.Rotate(0, tiltOffset, 0);
        }
    }
}