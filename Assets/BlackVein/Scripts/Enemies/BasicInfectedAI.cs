using UnityEngine;
using UnityEngine.AI;

public class BasicInfectedAI : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Movement Settings")]
    public float moveSpeed = 1.8f;
    public float rotationSpeed = 8f;
    public float stopDistance = 1.6f;

    [Header("Attack Settings")]
    public int attackDamage = 10;
    public float attackRange = 1.8f;
    public float attackCooldown = 1.25f;

    private NavMeshAgent navMeshAgent;
    private DamageableTarget damageableTarget;
    private PlayerSafeRoomState targetSafeRoomState;

    private float attackCooldownTimer;

    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        damageableTarget = GetComponent<DamageableTarget>();

        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void Start()
    {
        if (navMeshAgent != null)
        {
            navMeshAgent.speed = moveSpeed;
            navMeshAgent.stoppingDistance = stopDistance;
            navMeshAgent.updateRotation = true;
        }

        if (target != null)
        {
            targetSafeRoomState = target.GetComponent<PlayerSafeRoomState>();
        }
    }

    private void Update()
    {
        UpdateCooldowns();

        if (target == null || navMeshAgent == null)
        {
            return;
        }

        if (targetSafeRoomState != null && targetSafeRoomState.IsInSafeRoom)
        {
            StopMoving();
            return;
        }

        float distanceToTarget = Vector3.Distance(transform.position, target.position);

        if (distanceToTarget <= attackRange)
        {
            StopMoving();
            RotateTowardTarget();
            TryAttack();
            return;
        }

        ChaseTarget();
    }

    public void ResetEnemyState()
    {
        if (navMeshAgent != null)
        {
            navMeshAgent.enabled = false;
        }

        transform.position = startPosition;
        transform.rotation = startRotation;

        if (navMeshAgent != null)
        {
            navMeshAgent.enabled = true;
            navMeshAgent.Warp(startPosition);
            navMeshAgent.isStopped = false;
        }

        attackCooldownTimer = 0f;

        if (damageableTarget != null)
        {
            damageableTarget.ResetHealth();
        }

        Debug.Log(gameObject.name + " reset to start position.");
    }

    private void ChaseTarget()
    {
        navMeshAgent.isStopped = false;
        navMeshAgent.speed = moveSpeed;
        navMeshAgent.SetDestination(target.position);
    }

    private void StopMoving()
    {
        navMeshAgent.isStopped = true;
        navMeshAgent.ResetPath();
    }

    private void TryAttack()
    {
        if (attackCooldownTimer > 0f)
        {
            return;
        }

        attackCooldownTimer = attackCooldown;

        PlayerHealthController playerHealth = target.GetComponent<PlayerHealthController>();

        if (playerHealth != null)
        {
            Debug.Log("Basic Infected attacked Shiva.");
            playerHealth.TakeDamage(attackDamage);
        }
    }

    private void UpdateCooldowns()
    {
        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }
    }

    private void RotateTowardTarget()
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}