using System;
using System.Collections;
using UnityEngine;

public class KnightAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    [SerializeField] private DamageCaster attackZone;
    private Rigidbody playerRigidbody;

    private void Awake()
    {
        playerRigidbody = GetComponentInParent<Rigidbody>();
        attackZone.DisableCaster();
    }

    public void ExcuteAttack(Action onAttackStart, Action onAttackEnd)
    {
        StartCoroutine(AttackDelay(onAttackStart, onAttackEnd));
        StartCoroutine(AttackDash());
        StartCoroutine(ShowAttackZone());
    }
    public void ExcuteSkill(Action onSkillStart, Action onSkillEnd)
    {
        
    }

    IEnumerator AttackDelay(Action onAttackStart, Action onAttackEnd)
    {
        onAttackStart?.Invoke();
        yield return new WaitForSeconds(pieceData.attackCooldown);
        onAttackEnd?.Invoke();
    }

    IEnumerator AttackDash()
    {
        playerRigidbody.AddForce(transform.forward * pieceData.attackDashForce, ForceMode.Impulse);
        yield return new WaitForSeconds(pieceData.attackDashDuration);
        playerRigidbody.linearVelocity = Vector3.zero;
    }

    IEnumerator ShowAttackZone()
    {
        attackZone.EnableCaster(transform.forward, pieceData.attackDamage, pieceData.attackNuckbackForce);
        yield return new WaitForSeconds(0.1f);
        attackZone.DisableCaster();
    }
}