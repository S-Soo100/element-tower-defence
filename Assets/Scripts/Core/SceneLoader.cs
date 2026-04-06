using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadGameScene() => LoadScene("GameScene");
    public void LoadTitleScene() => LoadScene("TitleScene");
    public void LoadVictoryScene() => LoadScene("VictoryScene");
    public void LoadDefeatScene() => LoadScene("DefeatScene");
}
