using System;
using UnityEngine;

public interface IPieceAction
{
    void ExcuteAttack(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd);
    void ExcuteSkill(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd);
    void Initialize(PlayerController pc);
    PlayerController.PlayerState GetPlayerState();
}
