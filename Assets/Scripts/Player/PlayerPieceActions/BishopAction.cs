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
        StartCoroutine(AttackRoutine(targetLayer, onAttackStart, onAttackEnd));
    }
    public void ExcuteSkill(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        StartCoroutine(SkillRoutine(targetLayer, onSkillStart, onSkillEnd));
    }

    private IEnumerator AttackRoutine(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd)
    {
        onAttackStart?.Invoke();
        yield return new WaitForSeconds(pieceData.attackWindup);
        playerController.playerMovement.AddImpact(transform.forward, pieceData.attackDashForce, 10f);
        attackZone.EnableCaster(targetLayer, pieceData.attackDamage, pieceData.attackKnockbackForce);
        yield return new WaitForSeconds(pieceData.attackDashDuration);
        attackZone.DisableCaster();

        yield return new WaitForSeconds(pieceData.attackDelay);
        onAttackEnd?.Invoke();
    }
    
    private IEnumerator SkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();
        yield return new WaitUntil(() => playerController.playerInput.mouseLeftClick || playerController.playerInput.mouseRightClick);

        int remainedShot = 5;

        while (remainedShot > 0 && playerController.playerState == PlayerController.PlayerState.AimingSkill)
        {
            yield return new WaitUntil(() => playerController.playerInput.mouseLeftClick || playerController.playerInput.mouseRightClick);

            if (playerController.playerInput.mouseRightClick)
            {
                Debug.Log("스킬 취소!");
                break;
            }

            remainedShot--;

            returnSkillState = PlayerController.PlayerState.Skill;

            onSkillStart?.Invoke();

            yield return new WaitForSeconds(pieceData.skillWindup);
            playerController.playerMovement.AddImpact(transform.forward, pieceData.skillDashForce, 10f);
            skillZone.EnableCaster(targetLayer, pieceData.skillDamage, pieceData.skillKnockbackForce);
            yield return new WaitForSeconds(pieceData.skillDashDuration);
            skillZone.DisableCaster();
            yield return new WaitForSeconds(pieceData.skillDelay);

            returnSkillState = PlayerController.PlayerState.AimingSkill;
            onSkillStart?.Invoke();
        }

        onSkillEnd?.Invoke();
    }
}