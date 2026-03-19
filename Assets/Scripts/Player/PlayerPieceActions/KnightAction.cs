using System;
using System.Collections;
using UnityEngine;

public class KnightAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    [SerializeField] private DamageCaster attackZone;
    private PlayerController playerController;
    private CharacterController playerCharacterController;

    private void Awake()
    {
        playerCharacterController = GetComponentInParent<CharacterController>();
        attackZone.DisableCaster();
    }

    public void Initialize(PlayerController pc)
    {
        if (playerController == null)
        {
            playerController = pc;  
        }
    }

    public void ExcuteAttack(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd)
    {
        StartCoroutine(AttackDelay(onAttackStart, onAttackEnd));
        StartCoroutine(AttackRoutine(targetLayer));
    }
    public void ExcuteSkill(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        
    }

    private IEnumerator AttackDelay(Action onAttackStart, Action onAttackEnd)
    {
        onAttackStart?.Invoke();
        yield return new WaitForSeconds(pieceData.attackCooldown);
        onAttackEnd?.Invoke();
    }
    
    private IEnumerator AttackRoutine(LayerMask targetLayer)
    {
        yield return new WaitForSeconds(pieceData.attackWindup);
        playerController.playerMovement.AddImpact(transform.forward, pieceData.attackDashForce, 10f);
        yield return new WaitForSeconds(pieceData.attackDashDuration);
        attackZone.EnableCaster(targetLayer, pieceData.attackDamage, pieceData.attackNuckbackForce);
        yield return new WaitForSeconds(0.1f);
        attackZone.DisableCaster();
    }
}