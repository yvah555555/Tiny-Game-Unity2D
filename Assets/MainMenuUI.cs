using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public Button playButton;
    public Button quitButton;

    public static bool isGameStarted = false;

    void Awake()
    {
        isGameStarted = false;
        Time.timeScale = 0f;

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(StartGame);
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(QuitGame);
        }
    }

    public void StartGame()
    {
        isGameStarted = true;

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void ReturnToMainMenu()
    {
        isGameStarted = false;
        Time.timeScale = 0f;

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        
        foreach (var obj in FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            if (obj == null || obj is RectTransform) continue;

            if (obj.name.StartsWith("Enemy_") ||
                obj.name.StartsWith("Projectile") ||
                obj.name.StartsWith("OrbitKunai") ||
                obj.name.StartsWith("Item_") ||
                obj.name.StartsWith("Exp"))
            {
                Destroy(obj.gameObject);
            }
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}