using System;
using System.Collections;
using UnityEngine;

public class QueenAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    [SerializeField] private GameObject attackZone;
    [SerializeField] private DamageCaster skillZone;
    [SerializeField] private DamageCaster enhancedSkillZone;
    [SerializeField] private LayerMask groundLayer;
    private GameObject currentAttackZone = null;
    private PlayerController.PlayerState returnSkillState = PlayerController.PlayerState.Skill;
    private PlayerController playerController;
    public bool IsSkillRecastable => false;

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

    private IEnumerator AttackRoutine(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd)
    {
        onAttackStart?.Invoke();
        
        Vector3 mouseTargetPosition = GetMouseFloorPosition();
        Vector3 finalPosition = playerController.transform.position;

        if (mouseTargetPosition != Vector3.zero)
        {
            Vector3 startPosition = playerController.transform.position;

            Vector3 startFlatPosition = new Vector3(startPosition.x, 0, startPosition.z);
            Vector3 targetFlatPosition = new Vector3(mouseTargetPosition.x, 0, mouseTargetPosition.z);

            Vector3 offset = targetFlatPosition - startFlatPosition;

            offset = Vector3.ClampMagnitude(offset, pieceData.attackLength);

            finalPosition = new Vector3(startPosition.x + offset.x, 1f, startPosition.z + offset.z);
        }

        yield return new WaitForSeconds(pieceData.attackWindup);

        if (currentAttackZone != null)
        {
            Destroy(currentAttackZone);
        }

        currentAttackZone = Instantiate(attackZone, finalPosition, Quaternion.identity);
        DamageCaster currentAttackDamageCaster = currentAttackZone.GetComponent<DamageCaster>();
        currentAttackDamageCaster.EnableCaster(targetLayer, pieceData.attackDamage, pieceData.attackKnockbackForce, pieceData.attackStunTime);

        Destroy(currentAttackZone, pieceData.attackDashDuration);

        yield return new WaitForSeconds(pieceData.attackDelay);
        onAttackEnd?.Invoke();
    }

    private IEnumerator SkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();

        yield return new WaitForSeconds(pieceData.skillWindup);
        playerController.playerMovement.AddImpact(transform.forward, pieceData.skillDashForce, 10f);
        skillZone.EnableCaster(targetLayer, pieceData.skillDamage, pieceData.skillKnockbackForce, pieceData.skillStunTime);
        yield return new WaitForSeconds(pieceData.skillDashDuration);
        skillZone.DisableCaster();

        playerController.playerPromotion.SacrificeCurrentPiece();
        yield return new WaitForSeconds(pieceData.skillDelay);
        onSkillEnd?.Invoke();
    }

    private IEnumerator EnhancedSkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();

        yield return new WaitForSeconds(pieceData.enhancedSkillWindup);
        playerController.playerMovement.AddImpact(transform.forward, pieceData.enhancedSkillDashForce, 10f);
        enhancedSkillZone.EnableCaster(targetLayer, pieceData.enhancedSkillDamage, pieceData.enhancedSkillKnockbackForce, pieceData.enhancedSkillStunTime);
        yield return new WaitForSeconds(pieceData.enhancedSkillDashDuration);
        enhancedSkillZone.DisableCaster();

        playerController.playerPromotion.SacrificeCurrentPiece();
        yield return new WaitForSeconds(pieceData.skillDelay);

        yield return new WaitForSeconds(pieceData.skillWindup);
        playerController.playerMovement.AddImpact(transform.forward, pieceData.skillDashForce, 10f);
        skillZone.EnableCaster(targetLayer, pieceData.skillDamage, pieceData.skillKnockbackForce, pieceData.skillStunTime);
        yield return new WaitForSeconds(pieceData.skillDashDuration);
        skillZone.DisableCaster();

        playerController.playerPromotion.SacrificeCurrentPiece();
        yield return new WaitForSeconds(pieceData.skillDelay);
        onSkillEnd?.Invoke();
    }

    private Vector3 GetMouseFloorPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
        {
            return hit.point;
        }

        return Vector3.zero; 
    }
}