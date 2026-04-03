using System;
using System.Collections;
using UnityEngine;

public class RookAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    [SerializeField] private DamageCaster attackZone;
    [SerializeField] private DamageCaster skillZone;
    [SerializeField] private DamageCaster enhancedSkillZone;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private GameObject mirageRookPrefab;
    private GameObject activeDecoyRook = null;
    private PlayerController.PlayerState returnSkillState = PlayerController.PlayerState.Skill;
    private PlayerController playerController;
    private float attackGauge = 1f;
    private float maxAttackGauge = 2f;
    private float initialAttackGauge = 1f;
    private float recastEndTime = 0f;
    public bool IsSkillRecastable => 
        pieceData.isEnhancedSkillEnable && 
        activeDecoyRook != null && 
        Time.time <= recastEndTime;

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
        if (IsSkillRecastable)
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

        recastEndTime = Time.time + pieceData.enhancedSkillCooldown;

        onSkillEnd?.Invoke();
    }

    private IEnumerator EnhancedSkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        recastEndTime = 0f;

        onSkillStart.Invoke();

        Vector3 startPos = playerController.transform.position;
        Vector3 offset = (activeDecoyRook.transform.position - playerController.transform.position).normalized;
        Vector3 finalPos = activeDecoyRook.transform.position - offset;

        transform.root.gameObject.layer = LayerMask.NameToLayer("GhostPlayer");
        skillZone.EnableCaster(targetLayer, pieceData.skillDamage, pieceData.skillKnockbackForce, pieceData.skillStunTime);

        playerController.playerCharacterController.enabled = false;

        float dashSpeed = pieceData.enhancedSkillDashForce; 
        while (Vector3.Distance(playerController.transform.position, finalPos) > 0.01f) 
        {
            playerController.transform.position = Vector3.MoveTowards(
                playerController.transform.position, 
                finalPos, 
                dashSpeed * Time.deltaTime
            );
            
            yield return null; 
        }

        skillZone.DisableCaster();
        ClearOverlapArea(targetLayer);
        transform.root.gameObject.layer = LayerMask.NameToLayer("Player");
        playerController.playerCharacterController.enabled = true;

        Destroy(activeDecoyRook);
        activeDecoyRook = null;

        enhancedSkillZone.EnableCaster(targetLayer, pieceData.enhancedSkillDamage, pieceData.enhancedSkillKnockbackForce, pieceData.enhancedSkillStunTime);
        yield return new WaitForSeconds(0.1f);
        enhancedSkillZone.DisableCaster();

        yield return new WaitForSeconds(pieceData.enhancedSkillDelay);
        onSkillEnd.Invoke();
    }

    private void ClearOverlapArea(LayerMask targetLayer)
    {
        float radius = playerController.playerCharacterController.radius + 0.1f;
        Vector3 bottom = transform.position + Vector3.up * playerController.playerCharacterController.stepOffset;
        Vector3 top = transform.position + Vector3.up * (playerController.playerCharacterController.height - playerController.playerCharacterController.radius);

        Collider[] overlappedEnemies = Physics.OverlapCapsule(bottom, top, radius, targetLayer);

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

    private Vector3 GetMouseFloorPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        
        int combinedMask = groundLayer | obstacleLayer;
        
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, combinedMask))
        {
            if ((obstacleLayer.value & (1 << hit.collider.gameObject.layer)) != 0)
            {
                return Vector3.zero; 
            }
            
            return hit.point;
        }

        return Vector3.zero; 
    }
}