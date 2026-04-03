using System;
using UnityEngine;

public interface IPieceAction
{
    void ExcuteAttack(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd);
    void ExcuteSkill(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd);
    void Initialize(PlayerController pc);
    PlayerController.PlayerState GetPlayerState();
    
    /// <summary>
    /// 강화 스킬을 현재 재시전할 수 있는지 확인
    /// </summary>
    bool IsSkillRecastable { get; }
}
