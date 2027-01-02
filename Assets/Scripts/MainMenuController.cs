using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] GameObject title;
    [SerializeField] GameObject buttonList;
    [SerializeField] Button startButton;
    [SerializeField] Button settingsButton;
    [SerializeField] Button quitButton;
    [SerializeField] SettingsPanel settingsPanel;

    void Awake()
    {
        startButton.onClick.AddListener(StartGame);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(QuitGame);

        settingsPanel.Closed += OnSettingsClosed;
        settingsPanel.gameObject.SetActive(false);
    }

    void Update()
    {
        if (settingsPanel.gameObject.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            settingsPanel.Back();
    }

    void StartGame()
    {
        startButton.interactable = false;
        SceneManager.LoadScene("Level01");
    }

    void OpenSettings()
    {
        title.SetActive(false);
        buttonList.SetActive(false);
        settingsPanel.gameObject.SetActive(true);
    }

    void OnSettingsClosed()
    {
        title.SetActive(true);
        buttonList.SetActive(true);
    }

    void QuitGame()
    {
        Debug.Log("退出游戏");
        Application.Quit();
    }

    void OnDestroy()
    {
        settingsPanel.Closed -= OnSettingsClosed;
    }
}
