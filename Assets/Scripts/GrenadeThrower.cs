using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class GrenadeThrower : MonoBehaviour
{
    [SerializeField] private GrenadeProjectile GrenadePrefab;
    [SerializeField] private Transform ThrowPoint;
    [SerializeField] private float ThrowForce = 16f;
    [SerializeField] private int GrenadeCount = 3;
    private ObjectPool<GrenadeProjectile> GrenadePool;
    public int RemainingGrenades => GrenadeCount;
    private void Awake()
    {
        GrenadePool = new ObjectPool<GrenadeProjectile>(
            CreateGrenade,
            grenade => grenade.gameObject.SetActive(true),
            grenade => grenade.gameObject.SetActive(false),
            grenade => Destroy(grenade.gameObject),
            true,
            6,
            20
        );
    }
    private GrenadeProjectile CreateGrenade()
    {
        GrenadeProjectile grenade = Instantiate(GrenadePrefab);
        grenade.SetPool(GrenadePool);
        return grenade;
    }
    private void Update()
    {
        if (Keyboard.current == null)
        {
            return;
        }
        if (Keyboard.current.gKey.wasPressedThisFrame && GrenadeCount > 0)
        {
            GrenadeCount--;
            GrenadeProjectile grenade = GrenadePool.Get();
            Vector3 velocity = ThrowPoint.forward * ThrowForce + Vector3.up * 2.5f;
            grenade.Launch(ThrowPoint.position, velocity);
        }
    }
}