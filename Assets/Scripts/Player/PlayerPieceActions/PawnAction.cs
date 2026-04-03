using System;
using System.Collections;
using UnityEngine;

public class PawnAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    [SerializeField] private DamageCaster attackZone;
    [SerializeField] private DamageCaster skillZone;
    [SerializeField] private GameObject enhancedSkillZone;
    private PlayerController.PlayerState returnSkillState = PlayerController.PlayerState.Skill;
    private PlayerController playerController;
    private GameObject currentPawnDecoy = null;
    private PlayerPawnDecoy currentPlayerPawnDecoy;
    public bool IsSkillRecastable => false;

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
        StartCoroutine(AttackRoutine(targetLayer, onAttackStart, onAttackEnd));
    }
    public void ExcuteSkill(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        if (pieceData.isEnhancedSkillEnable)
        {
            StartCoroutine(EnhancedSkillRoutine(targetLayer, onSkillStart, onSkillEnd));
        }
        else
        {
            StartCoroutine(SkillRoutine(targetLayer, onSkillStart, onSkillEnd));
        } 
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

    private IEnumerator AttackRoutine(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd)
    {
        onAttackStart?.Invoke();
        yield return new WaitForSeconds(pieceData.attackWindup);
        playerController.playerMovement.AddImpact(transform.forward, pieceData.attackDashForce, 10f);
        attackZone.EnableCaster(targetLayer, pieceData.attackDamage, pieceData.attackKnockbackForce, pieceData.attackStunTime);
        yield return new WaitForSeconds(pieceData.attackDashDuration);
        attackZone.DisableCaster();

        yield return new WaitForSeconds(pieceData.attackDelay);
        onAttackEnd?.Invoke();
    }
    private IEnumerator SkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();

        yield return new WaitForSeconds(pieceData.skillWindup);
        transform.root.gameObject.layer = LayerMask.NameToLayer("GhostPlayer");
        playerController.playerMovement.AddImpact(transform.forward, pieceData.skillDashForce, 10f);
        skillZone.EnableCaster(targetLayer, pieceData.skillDamage, pieceData.skillKnockbackForce, pieceData.skillStunTime);
        yield return new WaitForSeconds(pieceData.skillDashDuration);
        skillZone.DisableCaster();
        ClearOverlapArea(targetLayer);
        transform.root.gameObject.layer = LayerMask.NameToLayer("Player");

        yield return new WaitForSeconds(pieceData.skillDelay);
        onSkillEnd?.Invoke();
    }

    private IEnumerator EnhancedSkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();

        yield return new WaitForSeconds(pieceData.skillWindup);

        if (currentPawnDecoy != null)
        {
            Destroy(currentPawnDecoy);
        }
        currentPawnDecoy = Instantiate(enhancedSkillZone, transform.position, transform.rotation);
        currentPlayerPawnDecoy = currentPawnDecoy.GetComponent<PlayerPawnDecoy>();

        transform.root.gameObject.layer = LayerMask.NameToLayer("GhostPlayer");
        playerController.playerMovement.AddImpact(transform.forward, pieceData.skillDashForce, 10f);
        skillZone.EnableCaster(targetLayer, pieceData.skillDamage, pieceData.skillKnockbackForce, pieceData.skillStunTime);
        yield return new WaitForSeconds(pieceData.skillDashDuration);
        skillZone.DisableCaster();
        ClearOverlapArea(targetLayer);
        transform.root.gameObject.layer = LayerMask.NameToLayer("Player");

        yield return new WaitForSeconds(pieceData.skillDelay);
        onSkillEnd?.Invoke();

        currentPlayerPawnDecoy.DecoyDash(targetLayer, pieceData.enhancedSkillWindup, pieceData.enhancedSkillDashForce, pieceData.enhancedSkillDamage, pieceData.enhancedSkillKnockbackForce, pieceData.enhancedSkillDashDuration, pieceData.enhancedSkillDelay, pieceData.enhancedSkillStunTime);
        Destroy(currentPawnDecoy, pieceData.enhancedSkillDelay);
    }
}