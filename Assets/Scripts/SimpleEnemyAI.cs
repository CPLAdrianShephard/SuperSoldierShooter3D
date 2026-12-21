using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Pool;

[RequireComponent(typeof(NavMeshAgent))]
public class SimpleEnemyAI : MonoBehaviour
{
    [SerializeField] private float ChaseRange = 30f;
    [SerializeField] private float AttackRange = 16f;
    [SerializeField] private EnemyProjectile ProjectilePrefab;
    [SerializeField] private Transform FirePoint;
    [SerializeField] private float FireCooldown = 2.4f;
    [SerializeField] private float TelegraphDuration = 0.65f;
    [SerializeField] private float SpreadAngle = 7f;
    [SerializeField] private Renderer TelegraphRenderer;
    [SerializeField] private Color TelegraphColor = Color.yellow;
    private NavMeshAgent Agent;
    private Transform PlayerTarget;
    private SuperSoldierAbilities PlayerAbilities;
    private ObjectPool<EnemyProjectile> ProjectilePool;
    private float CooldownTimer;
    private bool IsPreparingShot;
    private Color BaseTelegraphColor;
    private Vector3 LastAimPoint;
    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();

        if (TelegraphRenderer != null && TelegraphRenderer.material != null)
        {
            BaseTelegraphColor = TelegraphRenderer.material.color;
        }
        if (ProjectilePrefab != null)
        {
            ProjectilePool = new ObjectPool<EnemyProjectile>(
                CreateProjectile,
                proj => proj.gameObject.SetActive(true),
                proj => proj.gameObject.SetActive(false),
                proj => Destroy(proj.gameObject),
                true,
                8,
                32
            );
        }
    }
    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            PlayerTarget = playerObject.transform;
            PlayerAbilities = playerObject.GetComponent<SuperSoldierAbilities>();
        }
    }
    private EnemyProjectile CreateProjectile()
    {
        EnemyProjectile projectile = Instantiate(ProjectilePrefab);
        projectile.SetPool(ProjectilePool);
        return projectile;
    }
    private void Update()
    {
        if (PlayerTarget == null || !Agent.isOnNavMesh)
        {
            return;
        }
        if (PlayerAbilities != null && PlayerAbilities.IsInvisible)
        {
            Agent.isStopped = true;
            return;
        }
        float distance = Vector3.Distance(transform.position, PlayerTarget.position);

        if (distance <= ChaseRange && distance > AttackRange && !IsPreparingShot)
        {
            Agent.isStopped = false;
            Agent.SetDestination(PlayerTarget.position);
        }
        else if (distance <= AttackRange)
        {
            Agent.isStopped = true;
            FacePlayer();

            CooldownTimer -= Time.deltaTime;
            if (CooldownTimer <= 0f && !IsPreparingShot)
            {
                StartCoroutine(TelegraphAndShoot());
            }
        }
        else
        {
            Agent.isStopped = true;
        }
    }
    private void FacePlayer()
    {
        Vector3 lookPos = PlayerTarget.position;
        lookPos.y = transform.position.y;
        transform.LookAt(lookPos);
    }
    private IEnumerator TelegraphAndShoot()
    {
        IsPreparingShot = true;
        if (TelegraphRenderer != null)
        {
            TelegraphRenderer.material.color = TelegraphColor;
        }
        yield return new WaitForSeconds(TelegraphDuration);
        if (TelegraphRenderer != null)
        {
            TelegraphRenderer.material.color = BaseTelegraphColor;
        }
        if (PlayerTarget != null && (PlayerAbilities == null || !PlayerAbilities.IsInvisible))
        {
            ShootProjectile();
        }
        CooldownTimer = FireCooldown;
        IsPreparingShot = false;
    }
    private void ShootProjectile()
    {
        if (ProjectilePool == null || FirePoint == null || PlayerTarget == null)
        {
            return;
        }
        Vector3 aimPoint = GetPlayerAimPoint();
        LastAimPoint = aimPoint;
        Vector3 baseDirection = (aimPoint - FirePoint.position).normalized;
        Quaternion spread = Quaternion.Euler(
            Random.Range(-SpreadAngle, SpreadAngle),
            Random.Range(-SpreadAngle, SpreadAngle),
            0f
        );
        Vector3 finalDirection = (spread * baseDirection).normalized;
        Debug.DrawLine(FirePoint.position, aimPoint, Color.red, 1.5f);
        EnemyProjectile projectile = ProjectilePool.Get();
        projectile.Launch(FirePoint.position, finalDirection);
    }
    public void ApplyWaveScaling(float speedMultiplier, float cooldownMultiplier)
    {
        if (Agent != null)
        {
            Agent.speed *= speedMultiplier;
        }
        FireCooldown = Mathf.Max(0.9f, FireCooldown * cooldownMultiplier);
    }
    private Vector3 GetPlayerAimPoint()
    {
        if (PlayerTarget.TryGetComponent(out CharacterController controller))
        {
            return controller.bounds.center;
        }
        return PlayerTarget.position + Vector3.up * 1.0f;
    }
}