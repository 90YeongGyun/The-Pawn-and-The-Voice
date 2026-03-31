using UnityEngine;
using System;
using System.Collections;

public class EnemyBishopAction : MonoBehaviour, IEnemyAction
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
        enemyController.enemyMovement.AddImpact(transform.forward, -10f, 10f);
        attackZone.EnableCaster(targetLayer, 10f, 10f, 0.2f);
        yield return new WaitForSeconds(0.1f);
        attackZone.DisableCaster();

        yield return new WaitForSeconds(0.2f);
        onAttackEnd?.Invoke();
    }
}
