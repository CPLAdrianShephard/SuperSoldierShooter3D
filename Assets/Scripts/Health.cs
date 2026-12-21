using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float MaxHealth = 100f;
    [SerializeField] private Renderer TargetRenderer;
    [SerializeField] private Color HitFlashColor = Color.red;
    [SerializeField] private float FlashDuration = 0.08f;
    private float CurrentHealth;
    private Color OriginalColor;
    private Coroutine FlashRoutine;
    private void Awake()
    {
        CurrentHealth = MaxHealth;

        if (TargetRenderer != null && TargetRenderer.material != null)
        {
            OriginalColor = TargetRenderer.material.color;
        }
    }
    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitDirection)
    {
        if (CurrentHealth <= 0f)
        {
            return;
        }
        CurrentHealth -= amount;
        if (TryGetComponent(out Rigidbody body))
        {
            body.AddForce(hitDirection * 4f, ForceMode.Impulse);
        }
        if (TargetRenderer != null)
        {
            if (FlashRoutine != null)
            {
                StopCoroutine(FlashRoutine);
            }
            FlashRoutine = StartCoroutine(FlashHit());
        }
        if (CurrentHealth <= 0f)
        {
            Die();
        }
    }
    private IEnumerator FlashHit()
    {
        TargetRenderer.material.color = HitFlashColor;
        yield return new WaitForSeconds(FlashDuration);
        TargetRenderer.material.color = OriginalColor;
    }
    private void Die()
    {
        gameObject.SetActive(false);
        OnDied?.Invoke(this);
        gameObject.SetActive(false);
    }
    public System.Action<Health> OnDied;
    public void ApplyWaveScaling(float healthMultiplier)
    {
        MaxHealth *= healthMultiplier;
        CurrentHealth = MaxHealth;
    }
}