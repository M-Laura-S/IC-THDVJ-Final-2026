
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text pauseText;

    private bool isPaused = false;

    void Update()
    {
        // Restart scene with F2
        if (Input.GetKeyDown(KeyCode.F2))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Pause and resume with ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isPaused = !isPaused;

            if (isPaused)
            {
                Time.timeScale = 0f;
                pauseText.gameObject.SetActive(true);
            }
            else
            {
                Time.timeScale = 1f;
                pauseText.gameObject.SetActive(false);
            }
        }
    }
}

