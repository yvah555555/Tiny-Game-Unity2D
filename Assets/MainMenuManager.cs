using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Tên Scene gameplay")]
    public string gameSceneName = "cs";

    [Header("Hiển thị Kỷ lục")]
    public Text highScoreText;

    [Header("Nền bản đồ chạy tự động")]
    public RawImage scrollingBackground;
    public Vector2 scrollSpeed = new Vector2(0.08f, 0.05f);

    private void Start()
    {
        Time.timeScale = 1f;

        int bestScore = PlayerPrefs.GetInt("HighScore", 0);
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);

        if (highScoreText != null)
        {
            highScoreText.text = $"KỶ LỤC CAO NHẤT: {bestScore} ĐIỂM  |  SINH TỒN: {Mathf.FloorToInt(bestTime)}s";
        }
    }

    private void Update()   
    {
        if (scrollingBackground != null)
        {
            Rect uv = scrollingBackground.uvRect;
            uv.x += scrollSpeed.x * Time.deltaTime;
            uv.y += scrollSpeed.y * Time.deltaTime;
            scrollingBackground.uvRect = uv;
        }
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}