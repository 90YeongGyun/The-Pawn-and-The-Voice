using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    [SerializeField] private DamageCaster attackZone;
    [SerializeField] private DamageCaster skillZone;
    [SerializeField] private DamageCaster enhancedSkillZone;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask obstacleLayer;
    private PlayerController.PlayerState returnSkillState = PlayerController.PlayerState.Skill;
    private PlayerController playerController;
    public bool IsSkillRecastable => false;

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

        yield return new WaitForSeconds(pieceData.attackWindup);
        transform.root.gameObject.layer = LayerMask.NameToLayer("GhostPlayer");
        playerController.playerMovement.AddImpact(transform.forward, pieceData.attackDashForce, 10f);
        yield return new WaitForSeconds(pieceData.attackDashDuration);
        attackZone.EnableCaster(targetLayer, pieceData.attackDamage, pieceData.attackKnockbackForce, pieceData.attackStunTime);
        yield return new WaitForSeconds(0.1f);
        ClearOverlapArea(targetLayer);
        transform.root.gameObject.layer = LayerMask.NameToLayer("Player");
        attackZone.DisableCaster();
        
        yield return new WaitForSeconds(pieceData.attackDelay);
        onAttackEnd?.Invoke();
    }

    private IEnumerator SkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();

        Vector3 mouseTargetPos = GetMouseFloorPosition();
        
        Vector3 startPos = playerController.transform.position; 
        Vector3 finalPos = startPos;

        if (mouseTargetPos != Vector3.zero)
        {
            Vector3 startFlat = new Vector3(startPos.x, 0, startPos.z);
            Vector3 targetFlat = new Vector3(mouseTargetPos.x, 0, mouseTargetPos.z);
            Vector3 direction = (targetFlat - startFlat).normalized;
            float distance = Vector3.Distance(startFlat, targetFlat);

            distance = Mathf.Min(distance, pieceData.skillLength);
            
            // ⭐️ 장애물 체크 적용
            finalPos = AdjustTargetPositionToObstacle(startPos, startPos + direction * distance);
        }

        yield return new WaitForSeconds(pieceData.skillWindup);
        playerController.playerCharacterController.enabled = false;
        transform.root.gameObject.layer = LayerMask.NameToLayer("GhostPlayer");

        float elapsed = 0f;
        while (elapsed < pieceData.skillDashDuration) 
        {
            elapsed += Time.deltaTime;
            float t = elapsed / pieceData.skillDashDuration;
            
            playerController.transform.position = Vector3.Lerp(startPos, finalPos, t);
            yield return null; 
        }
        playerController.transform.position = finalPos; 

        yield return new WaitForSeconds(0.1f);

        skillZone.EnableCaster(targetLayer, pieceData.skillDamage, pieceData.skillKnockbackForce, pieceData.skillStunTime); 
        yield return new WaitForSeconds(0.1f);
        
        ClearOverlapArea(targetLayer); 
        skillZone.DisableCaster();     

        transform.root.gameObject.layer = LayerMask.NameToLayer("Player");
        playerController.playerCharacterController.enabled = true;

        yield return new WaitForSeconds(pieceData.skillDelay);
        onSkillEnd?.Invoke();
    }

    private IEnumerator EnhancedSkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();

        Vector3 mouseTargetPos = GetMouseFloorPosition();
        
        Vector3 startPos = playerController.transform.position; 
        Vector3 finalPos = startPos;

        if (mouseTargetPos != Vector3.zero)
        {
            Vector3 startFlat = new Vector3(startPos.x, 0, startPos.z);
            Vector3 targetFlat = new Vector3(mouseTargetPos.x, 0, mouseTargetPos.z);
            Vector3 offset = targetFlat - startFlat;

            offset = Vector3.ClampMagnitude(offset, pieceData.enhancedSkillLength);
            finalPos = new Vector3(startPos.x + offset.x, startPos.y, startPos.z + offset.z);
        }

        List<Vector3> waypoints = CalculateZigZagWayPoints(startPos, finalPos);

        yield return new WaitForSeconds(pieceData.enhancedSkillWindup);
        playerController.playerCharacterController.enabled = false;
        transform.root.gameObject.layer = LayerMask.NameToLayer("GhostPlayer");

        foreach (var waypoint in waypoints)
        {
            Vector3 currentSegmentStart = playerController.transform.position;
            Vector3 currentSegmentEnd = AdjustTargetPositionToObstacle(currentSegmentStart, waypoint);

            float elapsed = 0f;
            while (elapsed < pieceData.enhancedSkillDashDuration) 
            {
                elapsed += Time.deltaTime;
                float t = elapsed / pieceData.enhancedSkillDashDuration;
                
                playerController.transform.position = Vector3.Lerp(currentSegmentStart, currentSegmentEnd, t);
                yield return null; 
            }
            playerController.transform.position = currentSegmentEnd; 

            yield return new WaitForSeconds(0.1f);

            skillZone.EnableCaster(targetLayer, pieceData.enhancedSkillDamage, pieceData.enhancedSkillKnockbackForce, pieceData.enhancedSkillStunTime); 
            yield return new WaitForSeconds(0.1f);
            
            ClearOverlapArea(targetLayer); 
            skillZone.DisableCaster();
        }

        transform.root.gameObject.layer = LayerMask.NameToLayer("Player");
        playerController.playerCharacterController.enabled = true;

        yield return new WaitForSeconds(pieceData.enhancedSkillDelay);
        onSkillEnd?.Invoke();
    }

    private List<Vector3> CalculateZigZagWayPoints(Vector3 startPosition, Vector3 endPosition)
    {
        List<Vector3> waypoints = new List<Vector3>();
        Vector3 lineVector = endPosition - startPosition;

        Vector3 rightVector = Vector3.Cross(Vector3.up, lineVector).normalized;

        float fixedOffset = Mathf.Max(pieceData.enhancedSkillRange, 1f);

        Vector3 p1 = startPosition + lineVector * 0.33f;
        Vector3 wp1 = p1 - rightVector * fixedOffset; 
        wp1.y = startPosition.y;
        waypoints.Add(wp1);

        Vector3 p2 = startPosition + lineVector * 0.66f;
        Vector3 wp2 = p2 + rightVector * fixedOffset; 
        wp2.y = startPosition.y;
        waypoints.Add(wp2);

        Vector3 wp3 = endPosition;
        wp3.y = startPosition.y;
        waypoints.Add(wp3);

        return waypoints;
    }

    private Vector3 AdjustTargetPositionToObstacle(Vector3 start, Vector3 target)
    {
        Vector3 direction = (target - start).normalized;
        float distance = Vector3.Distance(start, target);
        float radius = playerController.playerCharacterController.radius;

        if (Physics.SphereCast(start, radius, direction, out RaycastHit hit, distance, obstacleLayer))
        {
            return start + direction * (hit.distance); 
        }
        
        return target;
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