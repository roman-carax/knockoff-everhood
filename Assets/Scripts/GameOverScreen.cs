using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    [Tooltip("The root panel object to show/hide (this whole screen).")]
    public GameObject panel;
    [Tooltip("Name of THIS rhythm scene, used by the Retry button.")]
    public string rhythmSceneName = "RhythmGame";

    void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void Show()
    {
        if (panel != null) panel.SetActive(true);
        Time.timeScale = 0f;   // freeze the game
    }


    public void Retry()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(rhythmSceneName);
    }

    public void QuitToOverworld()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }
}