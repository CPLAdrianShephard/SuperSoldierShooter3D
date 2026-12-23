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
    [SerializeField] private BulletTracer TracerPrefab;
    [SerializeField] private Light MuzzleLight;
    [SerializeField] private AudioClip ReloadClip;
    private Coroutine MuzzleLightRoutine;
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
        if (HitMarkerTimer > 0f)
        {
            HitMarkerTimer -= Time.unscaledDeltaTime;
        }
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
    }
    private void Shoot()
    {
        CurrentAmmo--;
        NextFireTime = Time.time + FireRate;

        if (MuzzleFlash != null)
        {
            if (MuzzleLightRoutine != null)
            {
                StopCoroutine(MuzzleLightRoutine);
            }
            MuzzleLightRoutine = StartCoroutine(FlashMuzzleLight());
            MuzzleFlash.Play();
        }
       
        PlayVariedSound(ShotClip, 0.92f, 1.08f);
        bool hitAnyEnemy = false;
        Vector3 origin = PlayerCamera != null ? PlayerCamera.transform.position : transform.position;
        Vector3 forward = PlayerCamera != null ? PlayerCamera.transform.forward : transform.forward;
        for (int i = 0; i < Pellets; i++)
        {
            Vector3 direction = GetSpreadDirection(forward, SpreadAngle);
            Ray ray = new Ray(origin, direction);
            if (Physics.Raycast(ray, out RaycastHit hit, Range, HitMask))
            {
                SpawnTracer(hit.point);

                if (ImpactSparks != null)
                {
                    ParticleSystem sparks = Instantiate(ImpactSparks, hit.point, Quaternion.LookRotation(hit.normal));
                    Destroy(sparks.gameObject, 1.5f);
                }
                Health health = hit.collider.GetComponentInParent<Health>();
                if (health != null)
                {
                    float distanceFactor = Mathf.Clamp01(1.2f - (hit.distance / Range) * 0.5f);
                    health.TakeDamage(Damage * distanceFactor, hit.point, direction);
                    hitAnyEnemy = true;
                }
            }
            else
            {
                SpawnTracer(ray.origin + ray.direction * Range);
            }
        }

        if (hitAnyEnemy)
        {
            PlayVariedSound(HitClip, 0.98f, 1.15f);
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
        PlayVariedSound(ReloadClip, 0.96f, 1.04f);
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
    private void SpawnTracer(Vector3 hitPoint)
    {
        if (TracerPrefab == null || MuzzlePoint == null)
        {
            return;
        }
        BulletTracer tracer = Instantiate(TracerPrefab);
        tracer.Show(MuzzlePoint.position, hitPoint);
    }
    private System.Collections.IEnumerator FlashMuzzleLight()
    {
        MuzzleLight.enabled = true;
        yield return new WaitForSecondsRealtime(0.045f);
        MuzzleLight.enabled = false;
    }
}