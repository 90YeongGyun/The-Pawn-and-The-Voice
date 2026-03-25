using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealthPoint = 30;
    [SerializeField] private float chaseRange = 10f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private LayerMask targetLayer;
    private float currentHealthPoint;
    private float sqrChaseRange;
    private float sqrAttackRange;
    private float attackCooldown = 5f;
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
        currentTarget = playerTarget;
        currentHealthPoint = maxHealthPoint;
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

        if (sqrDistance <= sqrAttackRange)
        {
            if (enemyNavAgent.enabled)
            {
                enemyNavAgent.isStopped = true; 
                currentState = EnemyState.Attack;
            }
        }
        else if (sqrDistance > sqrChaseRange)
        {
            if (enemyNavAgent.enabled)
            {
                enemyNavAgent.isStopped = true;
                currentState = EnemyState.Idle;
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

            enemyAction.ExcuteAttack
            (
                targetLayer,
                onAttackStart: () =>
                    {
                    },
                onAttackEnd: () =>
                    {
                        currentState = EnemyState.Chase;
                    }
            );
            Debug.Log("Enemy attacked!");

            attackCooldown = 5f;
        }
        currentState = EnemyState.Chase;
    }

    private void UpdateHit()
    {
        StartCoroutine(DDelay());
        currentState = EnemyState.Idle;
    }

    IEnumerator DDelay()
    {
        yield return new WaitForSeconds(0.5f);
    }

    public void OnDamage(Vector3 pushDirection, float attackDamage, float knockbackForce)
    {
        currentHealthPoint -= attackDamage;

        currentState = EnemyState.Hit;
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
