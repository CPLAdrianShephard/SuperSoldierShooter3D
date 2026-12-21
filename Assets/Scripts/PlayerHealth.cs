using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float MaxHealth = 100f;
    [SerializeField] private float RestartDelay = 1.0f;
    public float CurrentHealth { get; private set; }
    public float MaxHealthValue => MaxHealth;
    private bool IsDead;
    private void Awake()

    {
        CurrentHealth = MaxHealth;
    }
    public void TakeDamage(float amount)
    {
        if (IsDead)
        {
            return;
        }
        CurrentHealth -= amount;
        if (CurrentHealth <= 0f)
        {
            CurrentHealth = 0f;
            IsDead = true;
            Time.timeScale = 1f;
            FindFirstObjectByType<GameEndUI>()?.ShowDefeat();
        }
    }
    private void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}