using System;
using UnityEngine;

public interface IPieceAction
{
    void ExcuteAttack(Action onAttackStart, Action onAttackEnd);
    void ExcuteSkill(Action onSkillStart, Action onSkillEnd);
}
