using System;
using System.Collections;
using UnityEngine;

public class PawnAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    private Rigidbody playerRigidbody;

    private void Awake()
    {
        playerRigidbody = GetComponentInParent<Rigidbody>();
    }

    public void ExcuteAttack(Action onAttackStart, Action onAttackEnd)
    {
        StartCoroutine(AttackDelay(onAttackStart, onAttackEnd));
        StartCoroutine(AttackDash());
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
}
