using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    [SerializeField] private float maxHealthPoint = 30;
    [SerializeField] private float chaseRange = 10f;
    [SerializeField] private float attackRange = 1f;

    [SerializeField] private float minRange = 0f;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Combat Stats")]
    [SerializeField] private LayerMask targetLayer;
    private float currentHealthPoint;
    private float sqrMinRange;
    private float sqrChaseRange;
    private float sqrAttackRange;
    private float attackCooldown;
    private float targetScanTimer = 0f;
    private float targetScanInterval = 0.2f;
    public EnemyMovement enemyMovement { get; private set; }
    public CharacterController enemyCharacterController { get; private set; }
    public IEnemyAction enemyAction { get; private set; }
    public NavMeshAgent enemyNavAgent { get; private set; }
    public EnemyHealthBar enemyHealthBar { get; private set; }
    public EnemyState currentState = EnemyState.Idle;
    public Transform playerTarget;
    private Transform currentTarget;

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        enemyCharacterController = GetComponent<CharacterController>();
        enemyNavAgent = GetComponent<NavMeshAgent>();
        enemyAction = GetComponent<IEnemyAction>();
        enemyHealthBar = GetComponent<EnemyHealthBar>();

        enemyMovement.Initialize(this);
        enemyAction.Initialize(this);
    }

    private void Start()
    {
        sqrChaseRange = chaseRange * chaseRange;
        sqrAttackRange = attackRange * attackRange;
        sqrMinRange = minRange * minRange;
        currentTarget = playerTarget;
        currentHealthPoint = maxHealthPoint;

        SetRandomCooldown();
    }

    private void Update()
    {
        targetScanTimer -= Time.deltaTime;
        if (targetScanTimer <= 0)
        {
            FindBestTarget();
            targetScanTimer = targetScanInterval;
        }

        if (currentTarget == null) 
        {
            currentTarget = playerTarget;
        }

        attackCooldown -= Time.deltaTime;

        switch (currentState)
        {
            case EnemyState.Idle:
                UpdateIdle();
                break;
            case EnemyState.Chase:
                UpdateChase();
                break;
            case EnemyState.Attack:
                UpdateAttack();
                break;
            case EnemyState.Hit:
                UpdateHit();
                break;
        }
    }

    private void FindBestTarget()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, chaseRange, targetLayer);

        Transform bestTarget = playerTarget;

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Decoy"))
            {
                bestTarget = hitCollider.transform;
            }
        }

        currentTarget = bestTarget;
    }

    private void UpdateIdle()
    {
        float sqrDistance = (currentTarget.position - transform.position).sqrMagnitude;
        
        if (sqrDistance <= sqrChaseRange)
        {
            currentState = EnemyState.Chase;
        }
    }

    private void UpdateChase()
    {
        float sqrDistance = (currentTarget.position - transform.position).sqrMagnitude;

        if (sqrDistance > sqrChaseRange)
        {
            if (enemyNavAgent.enabled)
            {
                enemyNavAgent.isStopped = true; 
                currentState = EnemyState.Idle;
            }
        }
        else if (sqrDistance < sqrMinRange)
        {
            if (enemyNavAgent.enabled)
            {
                enemyNavAgent.isStopped = false;
                Vector3 fleeDirection = (transform.position - currentTarget.position).normalized;
                Vector3 fleeTarget = transform.position + fleeDirection * 2f;
                enemyNavAgent.SetDestination(fleeTarget);
            }
        }
        else if (sqrDistance <= sqrAttackRange)
        {
            Vector3 directionToTarget = (currentTarget.position - transform.position).normalized;
            float distanceToTarget = Mathf.Sqrt(sqrDistance);

            Vector3 rayOrigin = transform.position + Vector3.up * 1f;

            if(!Physics.Raycast(rayOrigin, directionToTarget, distanceToTarget, obstacleLayer))
            {
                if (attackCooldown <= 0)
                {
                    if (enemyNavAgent.enabled) 
                    {
                        enemyNavAgent.isStopped = true;
                    }
                    currentState = EnemyState.Attack;
                }
                else
                {
                    if (enemyNavAgent.enabled)
                    {
                        enemyNavAgent.isStopped = true;
                    }

                    Vector3 lookDirection = directionToTarget;
                    lookDirection.y = 0;
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDirection), Time.deltaTime * 5f);
                }
            }
            else
            {
                if (enemyNavAgent.enabled)
                {
                    enemyNavAgent.isStopped = false;
                    enemyNavAgent.SetDestination(currentTarget.position);
                }
            }
        }
        else
        {
            if (enemyNavAgent.enabled)
            {
                enemyNavAgent.isStopped = false;
                enemyNavAgent.SetDestination(currentTarget.position);
            }
        }
    }

    private void UpdateAttack()
    {
        if (attackCooldown <= 0)
        {
            Vector3 attackDirection = (currentTarget.transform.position - transform.position).normalized;
            attackDirection.y = 0;
            transform.rotation = Quaternion.LookRotation(attackDirection);

            SetRandomCooldown();

                enemyAction.ExcuteAttack
                (
                    targetLayer,
                    onAttackStart: () =>{   },
                    onAttackEnd: () =>
                        {
                            currentState = EnemyState.Chase;
                        }
                );
        }
    }

    private void UpdateHit()
    {
        
    }

    private void SetRandomCooldown()
    {
        attackCooldown = UnityEngine.Random.Range(2f, 3.5f);
    }

    IEnumerator StunDelay(float stunTime)
    {
        currentState = EnemyState.Hit;
        yield return new WaitForSeconds(stunTime);
        currentState = EnemyState.Idle;
    }

    public void OnDamage(Vector3 pushDirection, float attackDamage, float knockbackForce, float stunTime)
    {
        currentHealthPoint -= attackDamage;

        StartCoroutine(StunDelay(stunTime));
        enemyHealthBar.UpdateHealthBar(currentHealthPoint, maxHealthPoint);
        
        if (currentHealthPoint <= 0)
        {
            Die();
            return;
        }

        enemyMovement.AddImpact(pushDirection, knockbackForce, 10f);
    }

    private void Die()
    {
        gameObject.SetActive(false);
    }

    public enum EnemyState
    {
        Idle,
        Chase,
        Attack,
        Hit
    }
}
