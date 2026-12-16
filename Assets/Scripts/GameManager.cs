using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager
{

    public static void GameOver()
    {
        SceneManager.LoadSceneAsync("GameOver",  LoadSceneMode.Additive);
    }

    public static void GameStart()
    {
        SceneManager.LoadScene("Main");
    }

    public static void GameQuit()
    {
        Application.Quit();
    }
}
