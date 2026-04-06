using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverHandler : MonoBehaviour
{
    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameOver += LoadDefeat;
            GameManager.Instance.OnVictory += LoadVictory;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameOver -= LoadDefeat;
            GameManager.Instance.OnVictory -= LoadVictory;
        }
    }

    private void LoadDefeat()
    {
        SceneManager.LoadScene("DefeatScene");
    }

    private void LoadVictory()
    {
        SceneManager.LoadScene("VictoryScene");
    }
}
