using UnityEngine;
using UnityEngine.InputSystem;

public class SuperSoldierAbilities : MonoBehaviour
{
    [Header("Bullet Time")]
    [SerializeField] private float SlowTimeScale = 0.35f;
    [SerializeField] private float MaxBulletTimeEnergy = 100f;
    [SerializeField] private float BulletTimeDrainPerSecond = 30f;
    [SerializeField] private float BulletTimeRegenPerSecond = 15f;
    [Header("Invisibility")]
    [SerializeField] private Renderer[] PlayerRenderers;
    [SerializeField] private Material NormalMaterial;
    [SerializeField] private Material CloakMaterial;
    [SerializeField] private float MaxCloakEnergy = 100f;
    [SerializeField] private float CloakDrainPerSecond = 25f;
    [SerializeField] private float CloakRegenPerSecond = 12f;
    public bool IsInvisible { get; private set; }
    private float BulletTimeEnergy;
    private float CloakEnergy;
    private bool IsBulletTimeActive;
    private float BaseFixedDeltaTime;
    public float BulletTimeNormalized => MaxBulletTimeEnergy > 0f ? BulletTimeEnergy / MaxBulletTimeEnergy : 0f;
    public float CloakNormalized => MaxCloakEnergy > 0f ? CloakEnergy / MaxCloakEnergy : 0f;
    public bool IsBulletTimeEnabled => IsBulletTimeActive;
    private void Awake()
    {
        BulletTimeEnergy = MaxBulletTimeEnergy;
        CloakEnergy = MaxCloakEnergy;
        BaseFixedDeltaTime = Time.fixedDeltaTime;
    }
    private void Update()
    {
        HandleBulletTime();
        HandleInvisibility();
    }
    private void HandleBulletTime()
    {
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            if (!IsBulletTimeActive && BulletTimeEnergy > 10f)
            {
                SetBulletTime(true);
            }
            else
            {
                SetBulletTime(false);
            }
        }

        if (IsBulletTimeActive)
        {
            BulletTimeEnergy -= BulletTimeDrainPerSecond * Time.unscaledDeltaTime;
            if (BulletTimeEnergy <= 0f)
            {
                BulletTimeEnergy = 0f;
                SetBulletTime(false);
            }
        }
        else
        {
            BulletTimeEnergy = Mathf.Min(MaxBulletTimeEnergy, BulletTimeEnergy + BulletTimeRegenPerSecond * Time.unscaledDeltaTime);
        }
    }
    private void SetBulletTime(bool active)
    {
        IsBulletTimeActive = active;
        Time.timeScale = active ? SlowTimeScale : 1f;
        Time.fixedDeltaTime = BaseFixedDeltaTime * Time.timeScale;
    }
    private void HandleInvisibility()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!IsInvisible && CloakEnergy > 10f)
            {
                SetInvisible(true);
            }
            else
            {
                SetInvisible(false);
            }
        }
        if (IsInvisible)
        {
            CloakEnergy -= CloakDrainPerSecond * Time.unscaledDeltaTime;
            if (CloakEnergy <= 0f)
            {
                CloakEnergy = 0f;
                SetInvisible(false);
            }
        }
        else
        {
            CloakEnergy = Mathf.Min(MaxCloakEnergy, CloakEnergy + CloakRegenPerSecond * Time.unscaledDeltaTime);
        }
    }
    private void SetInvisible(bool active)
    {
        IsInvisible = active;

        if (PlayerRenderers == null)
        {
            return;
        }
        Material targetMat = active ? CloakMaterial : NormalMaterial;
        if (targetMat == null)
        {
            return;
        }
        foreach (Renderer rend in PlayerRenderers)
        {
            if (rend != null)
            {
                rend.material = targetMat;
            }
        }
    }
    private void OnDisable()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = BaseFixedDeltaTime;
    }
}