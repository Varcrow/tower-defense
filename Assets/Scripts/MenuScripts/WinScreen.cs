using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinScreen : MonoBehaviour
{
    [SerializeField] private GameObject winMenu;
    [SerializeField] private Button nextLevel;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;

    void Start()
    {
        winMenu.SetActive(false);

        nextLevel.onClick.AddListener(NextLevel);
        mainMenuButton.onClick.AddListener(MainMenuButton);
        quitButton.onClick.AddListener(QuitClick);
    }

    public void Show()
    {
        winMenu.SetActive(true);
    }

    void NextLevel()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            MainMenuButton();
    }

    void MainMenuButton()
    {
        SceneManager.LoadScene("MainMenu");
    }

    void QuitClick()
    {
        Application.Quit();
    }
}
