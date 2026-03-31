using UnityEngine;
using System;
using System.Collections;

public class EnemyPawnAction : MonoBehaviour, IEnemyAction
{
    private EnemyController enemyController;
    [SerializeField] private DamageCaster attackZone;

    public void Initialize(EnemyController ec)
    {
        enemyController = ec;
    }
    public void ExcuteAttack(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd)
    {
        StartCoroutine(AttackRoutine(targetLayer, onAttackStart, onAttackEnd));
    }

    private IEnumerator AttackRoutine(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd)
    {
        onAttackStart?.Invoke();

        yield return new WaitForSeconds(0.5f);
        transform.root.gameObject.layer = LayerMask.NameToLayer("GhostEnemy");
        enemyController.enemyMovement.AddImpact(transform.forward, 50f, 10f);
        attackZone.EnableCaster(targetLayer, 10f, 10f, 0.2f);
        yield return new WaitForSeconds(0.7f);
        attackZone.DisableCaster();
        ClearOverlapArea(targetLayer);
        transform.root.gameObject.layer = LayerMask.NameToLayer("Enemy");

        yield return new WaitForSeconds(0.3f);
        onAttackEnd?.Invoke();
    }

    private void ClearOverlapArea(LayerMask targetLayer)
    {
        float radius = enemyController.enemyCharacterController.radius + 0.1f;
        Vector3 bottom = transform.position + Vector3.up * enemyController.enemyCharacterController.stepOffset;
        Vector3 top = transform.position + Vector3.up * (enemyController.enemyCharacterController.height - enemyController.enemyCharacterController.radius);

        Collider[] overlappedEnemies = Physics.OverlapCapsule(bottom, top, radius, targetLayer);
        
        Debug.Log(123);

        foreach (var enemyCol in overlappedEnemies)
        {
            
            Vector3 pushDirection = enemyCol.transform.position - transform.position;
            pushDirection.y = 0;

            if (pushDirection == Vector3.zero)
            {
                pushDirection = UnityEngine.Random.insideUnitSphere;
                pushDirection.y = 0;
            }

            if (enemyCol.TryGetComponent<EnemyMovement>(out var enemyMove))
            {
                enemyMove.AddImpact(pushDirection.normalized, 10f, 10f);
            }
        }
    }
}
