using System;
using System.Collections;
using UnityEngine;

public class PawnAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    [SerializeField] private DamageCaster attackZone;
    [SerializeField] private DamageCaster skillZone;
    private PlayerController playerController;

    private void Awake()
    {
        attackZone.DisableCaster();
        skillZone.DisableCaster();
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
        StartCoroutine(SkillDelay(onSkillStart, onSkillEnd));
        StartCoroutine(SkillRoutine(targetLayer));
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
        attackZone.EnableCaster(targetLayer, pieceData.attackDamage, pieceData.attackNuckbackForce);
        yield return new WaitForSeconds(0.1f);
        attackZone.DisableCaster();
    }

    private IEnumerator SkillDelay(Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();
        yield return new WaitForSeconds(0.7f);
        onSkillEnd?.Invoke();
    }

    private IEnumerator SkillRoutine(LayerMask targetLayer)
    {
        yield return new WaitForSeconds(pieceData.attackWindup);
        transform.root.gameObject.layer = LayerMask.NameToLayer("GhostPlayer");
        playerController.playerMovement.AddImpact(transform.forward, 75f, 10f);
        skillZone.EnableCaster(targetLayer, pieceData.attackDamage, pieceData.attackNuckbackForce);
        yield return new WaitForSeconds(0.2f);
        skillZone.DisableCaster();
        transform.root.gameObject.layer = LayerMask.NameToLayer("Player");
    }
}