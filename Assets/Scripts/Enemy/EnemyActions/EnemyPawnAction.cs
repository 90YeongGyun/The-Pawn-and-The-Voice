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
        StartCoroutine(AttackDelay(onAttackStart, onAttackEnd));
        StartCoroutine(AttackRoutine(targetLayer));
    }

    IEnumerator AttackDelay(Action onAttackStart, Action onAttackEnd)
    {
        onAttackStart?.Invoke();
        yield return new WaitForSeconds(0.7f);
        onAttackEnd?.Invoke();
    }

        private IEnumerator AttackRoutine(LayerMask targetLayer)
    {
        yield return new WaitForSeconds(1f);
        enemyController.enemyMovement.AddImpact(transform.forward, 15f, 10f);
        attackZone.EnableCaster(targetLayer, 10, 10);
        yield return new WaitForSeconds(0.1f);
        attackZone.DisableCaster();
    }
}
