using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject mainMenuPanel;
   

    [Header("Scene Names")]
    [SerializeField] private string gameplaySceneName = "Gameplay";

    private void Start()
    {
        ShowMainMenu();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OpenOptions()
    {
        mainMenuPanel.SetActive(false);
        //optionsPanel.SetActive(true);
    }

    public void ShowMainMenu()
    {
        //optionsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game triggered");
        Application.Quit();
    }
}