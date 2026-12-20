using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SimpleEnemyAI : MonoBehaviour
{
    [SerializeField] private Transform PlayerTarget;
    [SerializeField] private SuperSoldierAbilities PlayerAbilities;
    [SerializeField] private float ChaseRange = 20f;
    [SerializeField] private float AttackRange = 10f;
    private NavMeshAgent Agent;
    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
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
        if (distance <= ChaseRange && distance > AttackRange)
        {
            Agent.isStopped = false;
            Agent.SetDestination(PlayerTarget.position);
        }
        else if (distance <= AttackRange)
        {
            Agent.isStopped = true;
            Vector3 lookPos = PlayerTarget.position;
            lookPos.y = transform.position.y;
            transform.LookAt(lookPos);
        }
        else
        {
            Agent.isStopped = true;
        }
    }
}