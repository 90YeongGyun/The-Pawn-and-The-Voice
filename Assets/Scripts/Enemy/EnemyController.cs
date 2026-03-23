using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour, IDamageable
{
    [SerializeField] private float healthPoint = 30;
    [SerializeField] private float chaseRange = 10f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private GameObject damagedZone;
    [SerializeField] private LayerMask targetLayer;
    private float sqrChaseRange;
    private float sqrAttackRange;
    private float attackCooldown = 5f;
    public EnemyMovement enemyMovement { get; private set; }
    public CharacterController enemyCharacterController { get; private set; }
    public IEnemyAction enemyAction { get; private set; }
    public NavMeshAgent enemyNavAgent { get; private set; }
    public EnemyState currentState = EnemyState.Idle;
    public Transform playerTarget;

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        enemyCharacterController = GetComponent<CharacterController>();
        enemyNavAgent = GetComponent<NavMeshAgent>();
        enemyAction = GetComponent<IEnemyAction>();

        enemyMovement.Initialize(this);
        enemyAction.Initialize(this);
    }

    private void Start()
    {
        sqrChaseRange = chaseRange * chaseRange;
        sqrAttackRange = attackRange * attackRange;
    }

    private void Update()
    {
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

    private void UpdateIdle()
    {
        // 최적화: Distance 대신 sqrMagnitude 사용
        float sqrDistance = (playerTarget.position - transform.position).sqrMagnitude;
        
        if (sqrDistance <= sqrChaseRange)
        {
            currentState = EnemyState.Chase;
        }
    }

    private void UpdateChase()
    {
        float sqrDistance = (playerTarget.position - transform.position).sqrMagnitude;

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
                enemyNavAgent.SetDestination(playerTarget.position);
            }
        }
    }

    private void UpdateAttack()
    {
        if (attackCooldown <= 0)
        {
            Vector3 attackDirection = (playerTarget.transform.position - transform.position).normalized;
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
        healthPoint -= attackDamage;
        Debug.Log($"{healthPoint} is remained");

        currentState = EnemyState.Hit;

        StartCoroutine(DShowDamaged());
        if (healthPoint <= 0)
        {
            Die();
            return;
        }

        enemyMovement.AddImpact(pushDirection, knockbackForce, 10f);
    }

    IEnumerator DShowDamaged()
    {
        damagedZone.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        damagedZone.SetActive(false);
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
