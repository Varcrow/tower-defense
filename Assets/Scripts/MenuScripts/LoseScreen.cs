using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class LoseScreen : MonoBehaviour
{
    [SerializeField] private Button retryLevel;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private GameObject loseMenu;

    void Start()
    {
        loseMenu.SetActive(false);

        retryLevel.onClick.AddListener(RetryScene);
        mainMenuButton.onClick.AddListener(MainMenuButton);
        quitButton.onClick.AddListener(QuitClick);
    }

    public void Show()
    {
        loseMenu.SetActive(true);
    }

    void RetryScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
