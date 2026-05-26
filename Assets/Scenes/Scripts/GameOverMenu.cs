using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    public void Restart()
    {
        Debug.Log("BUTTON CLICKED");
        SceneManager.LoadScene("MAINLEVEL");
    }
}