using System;
using System.Collections;
using UnityEngine;

public class RookAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    [SerializeField] private DamageCaster attackZone;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private GameObject mirageRookPrefab;
    private GameObject activeDecoyRook = null;
    private PlayerController.PlayerState returnSkillState = PlayerController.PlayerState.Skill;
    private PlayerController playerController;
    private float attackGauge = 1f;
    private float maxAttackGauge = 2f;
    private float initialAttackGauge = 1f;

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

        attackGauge = initialAttackGauge;

        while (playerController.playerInput.mouseLeftClickSustain && attackGauge < maxAttackGauge)
        {
            attackGauge += Time.deltaTime;
            yield return null;
        }

        yield return new WaitForSeconds(pieceData.attackWindup);
        playerController.playerMovement.AddImpact(transform.forward, pieceData.attackDashForce * attackGauge, 10f);
        attackZone.EnableCaster(targetLayer, pieceData.attackDamage * attackGauge, pieceData.attackKnockbackForce * attackGauge, pieceData.attackStunTime);
        yield return new WaitForSeconds(pieceData.attackDashDuration);
        attackZone.DisableCaster();

        yield return new WaitForSeconds(pieceData.attackDelay);
        attackGauge = initialAttackGauge;
        onAttackEnd?.Invoke();
    }

    private IEnumerator SkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();

        Vector3 mouseTargetPosition = GetMouseFloorPosition();

        Vector3 finalPosition = playerController.transform.position + playerController.transform.forward;

        if (mouseTargetPosition != Vector3.zero)
        {
            Vector3 startPosition = playerController.transform.position;

            Vector3 startFlatPosition = new Vector3(startPosition.x, 0, startPosition.z);
            Vector3 targetFlatPosition = new Vector3(mouseTargetPosition.x, 0, mouseTargetPosition.z);

            Vector3 offset = targetFlatPosition - startFlatPosition;

            offset = Vector3.ClampMagnitude(offset, pieceData.skillLength);

            finalPosition = new Vector3(startPosition.x + offset.x, 1f, startPosition.z + offset.z);
        }

        if (activeDecoyRook != null)
        {
            Destroy(activeDecoyRook);
        }

        yield return new WaitForSeconds(pieceData.skillWindup);

        activeDecoyRook = Instantiate(mirageRookPrefab, finalPosition, Quaternion.identity);
        Destroy(activeDecoyRook, pieceData.skillDashDuration);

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