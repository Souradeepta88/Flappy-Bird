using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicManager : MonoBehaviour
{
    public int playersscore;
    public Text scoretext;
    public GameObject gameOverScreen;
    public bool GameOver = false;

    [ContextMenu("Increase Score")]
    public void addScore()
    {
        playersscore += 1;
        scoretext.text = playersscore.ToString();
    }
    
    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameover()
    {
        GameOver = true;
        gameOverScreen.SetActive(true);
    }
}
