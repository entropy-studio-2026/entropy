using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] Button startButton;
    [SerializeField] Button quitButton;

    void Awake()
    {
        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    void StartGame()
    {
        startButton.interactable = false;
        SceneManager.LoadScene("Level01");
    }

    void QuitGame()
    {
        Debug.Log("退出游戏");
        Application.Quit();
    }
}
