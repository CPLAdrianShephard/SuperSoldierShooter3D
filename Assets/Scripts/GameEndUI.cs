using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndUI : MonoBehaviour
{
    [SerializeField] private GameObject DefeatPanel;
    [SerializeField] private GameObject VictoryPanel;
    private float BaseFixedDeltaTime;
    private void Awake()
    {
        BaseFixedDeltaTime = Time.fixedDeltaTime;

        if (DefeatPanel != null) DefeatPanel.SetActive(false);
        if (VictoryPanel != null) VictoryPanel.SetActive(false);
    }
    public void ShowDefeat()
    {
        Time.timeScale = 0f;
        Time.fixedDeltaTime = BaseFixedDeltaTime;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (DefeatPanel != null)
        {
            DefeatPanel.SetActive(true);
        }
    }
    public void ShowVictory()
    {
        Time.timeScale = 0f;
        Time.fixedDeltaTime = BaseFixedDeltaTime;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (VictoryPanel != null)
        {
            VictoryPanel.SetActive(true);
        }
    }
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = BaseFixedDeltaTime;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}