using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody))]
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float Speed = 14f;
    [SerializeField] private float Damage = 8f;
    [SerializeField] private float LifeTime = 5f;
    [SerializeField] private LayerMask HitMask;
    private Rigidbody Body;
    private ObjectPool<EnemyProjectile> OwnerPool;
    private float Timer;
    private bool IsReleased;
    private void Awake()
    {
        Body = GetComponent<Rigidbody>();
        Body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        Body.useGravity = false;
    }
    public void SetPool(ObjectPool<EnemyProjectile> pool)
    {
        OwnerPool = pool;
    }
    public void Launch(Vector3 position, Vector3 direction)
    {
        IsReleased = false;
        Timer = 0f;
        transform.position = position;
        transform.rotation = Quaternion.LookRotation(direction);
        Body.linearVelocity = Vector3.zero;
        Body.angularVelocity = Vector3.zero;
        Body.linearVelocity = direction.normalized * Speed;
    }
    private void Update()
    {
        if (IsReleased)
        {
            return;
        }
        Timer += Time.deltaTime;
        if (Timer >= LifeTime)
        {
            ReturnToPool();
        }
    }
    private void OnCollisionEnter(Collision collision)
    {

        if (IsReleased)
        {
            return;
        }
        int hitLayerBit = 1 << collision.gameObject.layer;
        if (HitMask.value != 0 && (HitMask.value & hitLayerBit) == 0)
        {
            return;
        }
        PlayerHealth playerHealth = collision.collider.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(Damage);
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