using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody))]
public class GrenadeProjectile : MonoBehaviour
{
    [Header("Explosion")]
    [SerializeField] private float FuseTime = 1.6f;
    [SerializeField] private float ExplosionRadius = 6.5f;
    [SerializeField] private float ExplosionDamage = 120f;
    [SerializeField] private LayerMask DamageMask;

    [Header("Juice / VFX & Audio")]
    [SerializeField] private GameObject ExplosionVfxPrefab;
    [SerializeField] private Light ExplosionLight;
    [SerializeField] private AudioClip ExplosionClip;
    [SerializeField] private float ExplosionVolume = 0.9f;
    private Rigidbody Body;
    private ObjectPool<GrenadeProjectile> OwnerPool;
    private Coroutine FuseRoutine;
    private bool HasExploded;
    private void Awake()
    {
        Body = GetComponent<Rigidbody>();
        Body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        Body.useGravity = true;
        if (ExplosionLight != null)
        {
            ExplosionLight.enabled = false;
        }
    }
    public void SetPool(ObjectPool<GrenadeProjectile> pool)
    {
        OwnerPool = pool;
    }
    public void Launch(Vector3 position, Vector3 velocity)
    {
        HasExploded = false;
        transform.position = position;
        transform.rotation = Random.rotation;
        Body.linearVelocity = Vector3.zero;
        Body.angularVelocity = Vector3.zero;
        Body.linearVelocity = velocity;
        Body.AddTorque(Random.insideUnitSphere * 8f, ForceMode.Impulse);
        if (FuseRoutine != null)
        {
            StopCoroutine(FuseRoutine);
        }
        FuseRoutine = StartCoroutine(FuseCountdown());
    }
    private IEnumerator FuseCountdown()
    {
        yield return new WaitForSeconds(FuseTime);
        Explode();
    }
    private void Explode()
    {
        if (HasExploded)
        {
            return;
        }
        HasExploded = true;
        Vector3 origin = transform.position;
        Collider[] hits = Physics.OverlapSphere(origin, ExplosionRadius, DamageMask);
        foreach (Collider hit in hits)
        {
            Health health = hit.GetComponentInParent<Health>();
            if (health == null)
            {
                continue;
            }
            Vector3 targetPoint = hit.ClosestPoint(origin);
            Vector3 direction = (targetPoint - origin).normalized;
            float distance = Vector3.Distance(origin, targetPoint);
            float falloff = Mathf.Clamp01(1f - (distance / ExplosionRadius) * 0.65f);
            health.TakeDamage(ExplosionDamage * falloff, targetPoint, direction);
        }
        if (ExplosionVfxPrefab != null)
        {
            GameObject vfx = Instantiate(ExplosionVfxPrefab, origin, Quaternion.identity);
            Destroy(vfx, 3f);
        }
        if (ExplosionClip != null)
        {
            AudioSource.PlayClipAtPoint(ExplosionClip, origin, ExplosionVolume);
        }
        ReleaseToPool();
    }
    private void ReleaseToPool()
    {
        FuseRoutine = null;

        if (OwnerPool != null)
        {
            OwnerPool.Release(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}