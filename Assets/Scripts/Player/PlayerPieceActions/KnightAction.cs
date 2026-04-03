using System;
using System.Collections;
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
            Vector3 offset = targetFlat - startFlat;

            offset = Vector3.ClampMagnitude(offset, pieceData.skillLength);
            finalPos = new Vector3(startPos.x + offset.x, 1f, startPos.z + offset.z);
        }

        yield return new WaitForSeconds(pieceData.skillWindup);
        playerController.playerCharacterController.enabled = false;
        transform.root.gameObject.layer = LayerMask.NameToLayer("GhostPlayer");
        
        Vector3 hoverPos = new Vector3(finalPos.x, finalPos.y + 3.0f, finalPos.z);

        float elapsed = 0f;
        while (elapsed < pieceData.skillDashDuration) 
        {
            elapsed += Time.deltaTime;
            float t = elapsed / pieceData.skillDashDuration;
            
            playerController.transform.position = Vector3.Lerp(startPos, hoverPos, t);
            yield return null; 
        }
        playerController.transform.position = hoverPos; 

        yield return new WaitForSeconds(0.15f); 

        elapsed = 0f;
        float slamDuration = 0.05f; 
        while (elapsed < slamDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / slamDuration;
            
            playerController.transform.position = Vector3.Lerp(hoverPos, finalPos, t);
            yield return null;
        }
        playerController.transform.position = finalPos; 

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

            offset = Vector3.ClampMagnitude(offset, pieceData.skillLength);
            finalPos = new Vector3(startPos.x + offset.x, 1f, startPos.z + offset.z);
        }

        yield return new WaitForSeconds(pieceData.enhancedSkillWindup);
        playerController.playerCharacterController.enabled = false;
        transform.root.gameObject.layer = LayerMask.NameToLayer("GhostPlayer");
        
        Vector3 hoverPos = new Vector3(finalPos.x, finalPos.y + 3.0f, finalPos.z);

        float elapsed = 0f;
        while (elapsed < pieceData.skillDashDuration) 
        {
            elapsed += Time.deltaTime;
            float t = elapsed / pieceData.skillDashDuration;
            
            playerController.transform.position = Vector3.Lerp(startPos, hoverPos, t);
            yield return null; 
        }
        playerController.transform.position = hoverPos; 

        yield return new WaitForSeconds(0.15f); 

        elapsed = 0f;
        float slamDuration = 0.05f; 
        while (elapsed < slamDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / slamDuration;
            
            playerController.transform.position = Vector3.Lerp(hoverPos, finalPos, t);
            yield return null;
        }
        playerController.transform.position = finalPos; 

        enhancedSkillZone.EnableCaster(targetLayer, pieceData.enhancedSkillDamage, pieceData.enhancedSkillKnockbackForce, pieceData.enhancedSkillStunTime); 
        yield return new WaitForSeconds(0.1f);
        
        ClearOverlapArea(targetLayer); 
        enhancedSkillZone.DisableCaster();     

        transform.root.gameObject.layer = LayerMask.NameToLayer("Player");
        playerController.playerCharacterController.enabled = true;

        yield return new WaitForSeconds(pieceData.enhancedSkillDelay);
        onSkillEnd?.Invoke();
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