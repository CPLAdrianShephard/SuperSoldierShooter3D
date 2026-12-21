using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth HealthComponent;
    [SerializeField] private WeaponSwitcher SwitcherComponent;
    [SerializeField] private GrenadeThrower GrenadeComponent;
    [SerializeField] private SuperSoldierAbilities AbilitiesComponent;
    [Header("Crosshair & Hitmarker")]
    [SerializeField] private Image CrosshairImage;
    [SerializeField] private Image HitMarkerImage;
    [Header("Health")]
    [SerializeField] private TMP_Text HealthText;
    [SerializeField] private Image HealthBar;
    [Header("Weapon & Ammo")]
    [SerializeField] private TMP_Text WeaponText;
    [SerializeField] private TMP_Text AmmoText;
    [SerializeField] private TMP_Text GrenadesText;
    [Header("Abilities")]
    [SerializeField] private Slider BulletTimeSlider;
    [SerializeField] private Slider CloakSlider;
    [SerializeField] private TMP_Text StatusText;
    private void Update()
    {
        UpdateHealth();
        UpdateWeaponAndAmmo();
        UpdateAbilities();
    }
    private void UpdateHealth()
    {
        if (HealthComponent == null)
        {
            return;
        }
        int hp = Mathf.CeilToInt(HealthComponent.CurrentHealth);
        if (HealthText != null)
        {
            HealthText.text = $"HP {hp}";
        }

        if (HealthBar != null)
        {
            float ratio = HealthComponent.MaxHealthValue > 0f
                ? HealthComponent.CurrentHealth / HealthComponent.MaxHealthValue
                : 0f;
            HealthBar.fillAmount = Mathf.Clamp01(ratio);
            HealthBar.color = ratio <= 0.3f ? Color.red : Color.white;
        }
    }
    private void UpdateWeaponAndAmmo()
    {
        if (GrenadesText != null && GrenadeComponent != null)
        {
            GrenadesText.text = $"GRENADES: {GrenadeComponent.RemainingGrenades}";
        }
        if (SwitcherComponent == null || SwitcherComponent.Weapons == null)
        {
            return;
        }
        HitscanWeapon activeWeapon = null;
        foreach (GameObject weaponObj in SwitcherComponent.Weapons)
        {
            if (weaponObj != null && weaponObj.activeInHierarchy)
            {
                activeWeapon = weaponObj.GetComponent<HitscanWeapon>();
                break;
            }
        }
        if (activeWeapon == null)
        {
            return;
        }
        if (WeaponText != null)
        {
            WeaponText.text = activeWeapon.CurrentWeaponName;
        }
        if (AmmoText != null)
        {
            AmmoText.text = activeWeapon.IsReloadingState
                ? "RELOADING..."
                : $"{activeWeapon.CurrentAmmoCount} / {activeWeapon.MaxAmmoCount}";
        }
        if (HitMarkerImage != null)
        {
            HitMarkerImage.enabled = activeWeapon.HitMarkerTimer > 0f;
        }
    }

    private void UpdateAbilities()
    {
        if (AbilitiesComponent == null)
        {
            return;
        }
        if (BulletTimeSlider != null)
        {
            BulletTimeSlider.value = AbilitiesComponent.BulletTimeNormalized;
        }
        if (CloakSlider != null)
        {
            CloakSlider.value = AbilitiesComponent.CloakNormalized;
        }
        if (StatusText != null)
        {
            string bt = AbilitiesComponent.IsBulletTimeEnabled ? "TIME: SLOW" : "TIME: NORM";
            string inv = AbilitiesComponent.IsInvisible ? "CLOAK: ON" : "CLOAK: OFF";
            StatusText.text = $"{bt} | {inv}";
        }
    }
}