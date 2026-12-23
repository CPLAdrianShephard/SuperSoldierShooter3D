using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class GrenadeThrower : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private GrenadeProjectile GrenadePrefab;
    [SerializeField] private Transform ThrowPoint;
    [SerializeField] private Camera PlayerCamera;
    [Header("Throwing")]
    [SerializeField] private float ThrowForce = 16f;
    [SerializeField] private float UpwardBoost = 2.2f;
    [SerializeField] private float ThrowCooldown = 0.6f;
    [SerializeField] private int GrenadeCount = 3;
    [Header("Audio")]
    [SerializeField] private AudioSource AudioSourceComponent;
    [SerializeField] private AudioClip ThrowClip;
    private ObjectPool<GrenadeProjectile> GrenadePool;
    private float NextThrowTime;
    public int RemainingGrenades => GrenadeCount;
    private void Awake()
    {
        if (GrenadePrefab != null)
        {
            GrenadePool = new ObjectPool<GrenadeProjectile>(
                CreateGrenade,
                g => g.gameObject.SetActive(true),
                g => g.gameObject.SetActive(false),
                g => Destroy(g.gameObject),
                true,
                4,
                16
            );
        }
    }
    private GrenadeProjectile CreateGrenade()
    {
        GrenadeProjectile grenade = Instantiate(GrenadePrefab);
        grenade.SetPool(GrenadePool);
        return grenade;
    }
    private void Update()
    {
        if (Keyboard.current == null || Time.unscaledTime < NextThrowTime)
        {
            return;
        }
        if (Keyboard.current.gKey.wasPressedThisFrame && GrenadeCount > 0)
        {
            ThrowGrenade();
        }
    }
    private void ThrowGrenade()
    {
        if (GrenadePool == null || ThrowPoint == null)
        {
            return;
        }
        GrenadeCount--;
        NextThrowTime = Time.unscaledTime + ThrowCooldown;
        Vector3 aimDirection = PlayerCamera != null
            ? PlayerCamera.transform.forward
            : ThrowPoint.forward;
        Vector3 velocity = aimDirection.normalized * ThrowForce + Vector3.up * UpwardBoost;
        GrenadeProjectile grenade = GrenadePool.Get();
        grenade.Launch(ThrowPoint.position, velocity);
        if (AudioSourceComponent != null && ThrowClip != null)
        {
            AudioSourceComponent.pitch = Random.Range(0.95f, 1.05f);
            AudioSourceComponent.PlayOneShot(ThrowClip);
        }
    }
}