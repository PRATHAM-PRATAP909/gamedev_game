using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverUI;

    void Start()
    {
        gameOverUI.SetActive(false);
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        gameOverUI.SetActive(true);
    }

    public void Restart()
    {
        Time.timeScale = 1f; // VERY IMPORTANT
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}