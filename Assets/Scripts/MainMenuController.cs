using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] Button startButton;

    void Awake()
    {
        startButton.onClick.AddListener(StartGame);
    }

    void StartGame()
    {
        startButton.interactable = false;
        SceneManager.LoadScene("Level01");
    }
}
