using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour, IDamageable
{
    [SerializeField] private float healthPoint = 30;
    public EnemyMovement enemyMovement { get; private set; }
    public CharacterController enemyCharacterController { get; private set; }

    private void Awake()
    {
        enemyMovement = GetComponent<EnemyMovement>();
        enemyCharacterController = GetComponent<CharacterController>();

        enemyMovement.Initialize(this);
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        
    }

    public void OnDamage(Vector3 pushDirection, float attackDamage, float knockbackForce)
    {
        healthPoint -= attackDamage;
        Debug.Log($"{healthPoint} is remained");

        if (healthPoint <= 0)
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
}
