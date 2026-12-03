using UnityEngine;

public class RhythmTrigger : MonoBehaviour
{
    public string rhythmSceneName = "RhythmGame";

    // call this from anywhere — zone, dialogue, cutscene, button
    public void TriggerTransition()
    {
        SceneTransition.instance.GoToScene(rhythmSceneName);
    }

    // automatic zone trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            TriggerTransition();
        }
    }
}