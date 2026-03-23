using UnityEngine;
using System;

public interface IEnemyAction
{
    void Initialize(EnemyController ec);
    public void ExcuteAttack(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd);
}

