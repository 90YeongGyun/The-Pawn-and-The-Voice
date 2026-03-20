using System;
using System.Collections;
using UnityEngine;

public class PawnAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    [SerializeField] private DamageCaster attackZone;
    [SerializeField] private DamageCaster skillZone;
    private PlayerController.PlayerState returnSkillState = PlayerController.PlayerState.Skill;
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

    private void ClearOverlapArea(LayerMask targetLayer)
    {
        float radius = playerController.playerCharacterController.radius + 0.1f;
        Vector3 bottom = transform.position + Vector3.up * playerController.playerCharacterController.stepOffset;
        Vector3 top = transform.position + Vector3.up * (playerController.playerCharacterController.height - playerController.playerCharacterController.radius);

        Collider[] overlappedEnemies = Physics.OverlapCapsule(bottom, top, radius, targetLayer);
        
        Debug.Log(123);

        foreach (var enemyCol in overlappedEnemies)
        {
            
            Vector3 pushDirection = enemyCol.transform.position - transform.position;
            pushDirection.y = 0;

            if (pushDirection == Vector3.zero)
            {
                pushDirection = UnityEngine.Random.insideUnitSphere;
                pushDirection.y = 0;
            }

            if (enemyCol.TryGetComponent<EnemyMovement>(out var enemyMove))
            {
                enemyMove.AddImpact(pushDirection.normalized, 10f, 10f);
            }
        }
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
        attackZone.EnableCaster(targetLayer, pieceData.attackDamage, pieceData.attackKnockbackForce);
        yield return new WaitForSeconds(0.1f);
        attackZone.DisableCaster();
    }

    private IEnumerator SkillDelay(Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();
        yield return new WaitForSeconds(0.6f);
        onSkillEnd?.Invoke();
    }

    private IEnumerator SkillRoutine(LayerMask targetLayer)
    {
        yield return new WaitForSeconds(pieceData.attackWindup);
        transform.root.gameObject.layer = LayerMask.NameToLayer("GhostPlayer");
        playerController.playerMovement.AddImpact(transform.forward, 75f, 10f);
        skillZone.EnableCaster(targetLayer, pieceData.attackDamage, pieceData.attackKnockbackForce);
        yield return new WaitForSeconds(0.2f);
        skillZone.DisableCaster();
        ClearOverlapArea(targetLayer);
        transform.root.gameObject.layer = LayerMask.NameToLayer("Player");
    }
}