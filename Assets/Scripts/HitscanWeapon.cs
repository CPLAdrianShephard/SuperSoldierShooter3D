using UnityEngine;
using UnityEngine.InputSystem;

public class HitscanWeapon : MonoBehaviour
{
    public enum WeaponMode
    {
        Pistol,
        AssaultRifle,
        Shotgun
    }
    [SerializeField] private string WeaponName = "Pistol";
    [SerializeField] private WeaponMode Mode = WeaponMode.Pistol;
    [SerializeField] private Camera PlayerCamera;
    [SerializeField] private Transform MuzzlePoint;
    [SerializeField] private LayerMask HitMask;
    [SerializeField] private float Damage = 25f;
    [SerializeField] private float Range = 100f;
    [SerializeField] private float FireRate = 0.25f;
    [SerializeField] private int Pellets = 1;
    [SerializeField] private float SpreadAngle = 1.5f;
    [SerializeField] private int MagazineSize = 12;
    [SerializeField] private float ReloadTime = 1.2f;
    [SerializeField] private AudioSource AudioSourceComponent;
    [SerializeField] private AudioClip ShotClip;
    [SerializeField] private AudioClip HitClip;
    [SerializeField] private ParticleSystem MuzzleFlash;
    [SerializeField] private ParticleSystem ImpactSparks;
    private int CurrentAmmo;
    private float NextFireTime;
    private bool IsReloading;
    private float RecoilOffset;
    public string CurrentWeaponName => WeaponName;
    public int CurrentAmmoCount => CurrentAmmo;
    public int MaxAmmoCount => MagazineSize;
    public bool IsReloadingState => IsReloading;
    public float HitMarkerTimer { get; private set; }
    private void Awake()
    {
        CurrentAmmo = MagazineSize;
    }
    private void OnEnable()
    {
        IsReloading = false;
    }
    private void Update()
    {
        RecoverRecoil();

        if (IsReloading || Mouse.current == null || Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame && CurrentAmmo < MagazineSize)
        {
            StartCoroutine(ReloadRoutine());
            return;
        }
        bool wantsToShoot = Mode == WeaponMode.AssaultRifle
            ? Mouse.current.leftButton.isPressed
            : Mouse.current.leftButton.wasPressedThisFrame;

        if (wantsToShoot && Time.time >= NextFireTime)
        {
            if (CurrentAmmo <= 0)
            {
                StartCoroutine(ReloadRoutine());
                return;
            }

            Shoot();
        }
        if (HitMarkerTimer > 0f)
        {
            HitMarkerTimer -= Time.unscaledDeltaTime;
        }
    }
    private void Shoot()
    {
        CurrentAmmo--;
        NextFireTime = Time.time + FireRate;

        if (MuzzleFlash != null)
        {
            MuzzleFlash.Play();
        }

        PlayVariedSound(ShotClip, 0.92f, 1.08f);
        bool hitAnyEnemy = false;
        for (int i = 0; i < Pellets; i++)
        {
            Vector3 direction = GetSpreadDirection(PlayerCamera.transform.forward, SpreadAngle);
            Ray ray = new Ray(PlayerCamera.transform.position, direction);
            if (Physics.Raycast(ray, out RaycastHit hit, Range, HitMask))
            {
                if (ImpactSparks != null)
                {
                    ParticleSystem sparks = Instantiate(ImpactSparks, hit.point, Quaternion.LookRotation(hit.normal));
                    Destroy(sparks.gameObject, 1.5f);
                }
                if (hit.collider.TryGetComponent(out Health health))
                {
                    float distanceFactor = Mathf.Clamp01(1.2f - (hit.distance / Range) * 0.5f);
                    health.TakeDamage(Damage * distanceFactor, hit.point, direction);
                    hitAnyEnemy = true;
                }
            }
        }

        if (hitAnyEnemy)
        {
            PlayVariedSound(HitClip, 0.98f, 1.15f);
            Debug.Log("HitMarker triggered!");
            HitMarkerTimer = 0.14f;
        }

        RecoilOffset = Mathf.Min(RecoilOffset + 0.08f, 0.25f);
    }
    private Vector3 GetSpreadDirection(Vector3 baseDirection, float angle)
    {
        if (angle <= 0.01f)
        {
            return baseDirection;
        }
        Quaternion spreadRot = Quaternion.Euler(
            Random.Range(-angle, angle),
            Random.Range(-angle, angle),
            0f
        );
        return (spreadRot * baseDirection).normalized;
    }
    private void RecoverRecoil()
    {
        RecoilOffset = Mathf.Lerp(RecoilOffset, 0f, Time.unscaledDeltaTime * 14f);
        transform.localPosition = new Vector3(0f, 0f, -RecoilOffset);
    }
    private System.Collections.IEnumerator ReloadRoutine()
    {
        IsReloading = true;
        yield return new WaitForSeconds(ReloadTime);
        CurrentAmmo = MagazineSize;
        IsReloading = false;
    }
    private void PlayVariedSound(AudioClip clip, float minPitch, float maxPitch)
    {
        if (AudioSourceComponent == null || clip == null)
        {
            return;
        }
        AudioSourceComponent.pitch = Random.Range(minPitch, maxPitch);
        AudioSourceComponent.PlayOneShot(clip);
    }
}