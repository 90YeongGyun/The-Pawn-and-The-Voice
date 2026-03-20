using System;
using System.Collections;
using UnityEngine;

public class BishopAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    [SerializeField] private DamageCaster attackZone;
    [SerializeField] private DamageCaster skillZone;
    private PlayerController.PlayerState returnSkillState = PlayerController.PlayerState.AimingSkill;
    private PlayerController playerController;

    private void Awake()
    {
        attackZone.DisableCaster();
    }

    public void Initialize(PlayerController pc)
    {
        if (playerController == null)
        {
            playerController = pc;  
        }
    }

    public PlayerController.PlayerState GetPlayerState()
    {
        return returnSkillState;
    }

    public void ExcuteAttack(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd)
    {
        StartCoroutine(AttackDelay(onAttackStart, onAttackEnd));
        StartCoroutine(AttackRoutine(targetLayer));
    }
    public void ExcuteSkill(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        StartCoroutine(SkillDelay(onSkillStart, onSkillEnd));
        StartCoroutine(SkillRoutine(targetLayer));
    }

    private IEnumerator AttackDelay(Action onAttackStart, Action onAttackEnd)
    {
        onAttackStart?.Invoke();
        yield return new WaitForSeconds(pieceData.attackCooldown);
        onAttackEnd?.Invoke();
    }
    
    private IEnumerator SkillDelay(Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();
        yield return new WaitForSeconds(pieceData.skillDelay);
        onSkillEnd?.Invoke();
    }

    private IEnumerator AttackRoutine(LayerMask targetLayer)
    {
        yield return new WaitForSeconds(pieceData.attackWindup);
        playerController.playerMovement.AddImpact(transform.forward, pieceData.attackDashForce, 10f);
        attackZone.EnableCaster(targetLayer, pieceData.attackDamage, pieceData.attackKnockbackForce);
        yield return new WaitForSeconds(0.1f);
        attackZone.DisableCaster();
    }
    
    private IEnumerator SkillRoutine(LayerMask targetLayer)
    {
        int remainedShot = 5;

        while (remainedShot > 0 && playerController.playerState == PlayerController.PlayerState.AimingSkill)
        {
            yield return new WaitUntil(() => playerController.playerInput.mouseLeftClick);

            remainedShot--;

            yield return new WaitForSeconds(pieceData.skillWindup);
            playerController.playerMovement.AddImpact(transform.forward, pieceData.skillDashForce, 10f);
            skillZone.EnableCaster(targetLayer, pieceData.skillDamage, pieceData.skillKnockbackForce);
            yield return new WaitForSeconds(0.1f);
            skillZone.DisableCaster();
            yield return new WaitForSeconds(0.2f); 
        }
    }
}