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
        //TODO Sounds from the Retry button doesn't play fully. This scene should be loaded async.
        SceneManager.LoadScene("Main");
    }

    public static void GameQuit()
    {
        Application.Quit();
    }
}
