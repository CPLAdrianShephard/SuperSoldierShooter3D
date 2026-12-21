using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody))]
public class GrenadeProjectile : MonoBehaviour
{
    [SerializeField] private float FuseTime = 2.0f;
    [SerializeField] private float ExplosionRadius = 6f;
    [SerializeField] private float ExplosionDamage = 90f;
    [SerializeField] private LayerMask DamageMask;
    [SerializeField] private ParticleSystem ExplosionEffect;
    private Rigidbody Body;
    private ObjectPool<GrenadeProjectile> OwnerPool;
    private float Timer;
    private bool IsReleased;
    private void Awake()
    {
        Body = GetComponent<Rigidbody>();
        Body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }
    public void SetPool(ObjectPool<GrenadeProjectile> pool)
    {
        OwnerPool = pool;
    }
    public void Launch(Vector3 position, Vector3 velocity)
    {
        IsReleased = false;
        Timer = 0f;
        transform.position = position;
        transform.rotation = Random.rotation;
        Body.linearVelocity = Vector3.zero;
        Body.angularVelocity = Vector3.zero;
        Body.AddForce(velocity, ForceMode.VelocityChange);
    }
    private void Update()
    {
        if (IsReleased)
        {
            return;
        }

        Timer += Time.deltaTime;
        if (Timer >= FuseTime)
        {
            Explode();
        }
    }
    private void Explode()
    {
        if (ExplosionEffect != null)
        {
            ParticleSystem vfx = Instantiate(ExplosionEffect, transform.position, Quaternion.identity);
            Destroy(vfx.gameObject, 2f);
        }
        Collider[] hits = Physics.OverlapSphere(transform.position, ExplosionRadius, DamageMask);
        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health != null)
            {
                Vector3 dir = (hit.transform.position - transform.position).normalized;
                health.TakeDamage(ExplosionDamage, hit.transform.position, dir);
            }
        }
        ReturnToPool();
    }
    private void ReturnToPool()
    {
        if (IsReleased)
        {
            return;
        }
        IsReleased = true;
        OwnerPool.Release(this);
    }
}