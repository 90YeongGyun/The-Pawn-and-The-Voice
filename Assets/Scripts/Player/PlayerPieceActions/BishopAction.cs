using System;
using System.Collections;
using UnityEngine;

public class BishopAction : MonoBehaviour, IPieceAction
{
    [SerializeField] private PlayerChessPieceData pieceData;
    [SerializeField] private DamageCaster attackZone;
    [SerializeField] private DamageCaster skillZone;
    [SerializeField] private DamageCaster enhancedSkillZone;
    
    private PlayerController.PlayerState returnSkillState = PlayerController.PlayerState.AimingSkill;
    private PlayerController playerController;
    public bool IsSkillRecastable => false;

    private void Awake() => attackZone.DisableCaster();

    public void Initialize(PlayerController pc)
    {
        if (playerController == null) playerController = pc;
    }

    public PlayerController.PlayerState GetPlayerState() => returnSkillState;

    public void ExcuteAttack(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd)
    {
        StartCoroutine(AttackRoutine(targetLayer, onAttackStart, onAttackEnd));
    }

    public void ExcuteSkill(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        if (pieceData.isEnhancedSkillEnable)
            StartCoroutine(EnhancedSkillRoutine(targetLayer, onSkillStart, onSkillEnd));
        else
            StartCoroutine(SkillRoutine(targetLayer, onSkillStart, onSkillEnd));
    }

    private IEnumerator AttackRoutine(LayerMask targetLayer, Action onAttackStart, Action onAttackEnd)
    {
        onAttackStart?.Invoke();
        yield return new WaitForSeconds(pieceData.attackWindup);
        playerController.playerMovement.AddImpact(transform.forward, pieceData.attackDashForce, 10f);
        attackZone.EnableCaster(targetLayer, pieceData.attackDamage, pieceData.attackKnockbackForce, pieceData.attackStunTime);
        yield return new WaitForSeconds(pieceData.attackDashDuration);
        attackZone.DisableCaster();
        onAttackEnd?.Invoke();
        yield return new WaitForSeconds(pieceData.attackDelay);
    }

    private IEnumerator SkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();
        
        yield return null;

        int remainedShot = 5;
        float timer = pieceData.skillDashDuration;

        while (remainedShot > 0 && playerController.playerState == PlayerController.PlayerState.AimingSkill)
        {
            while (!playerController.playerInput.mouseLeftClick)
            {
                timer -= Time.deltaTime;
                if (timer <= 0 || playerController.playerInput.mouseRightClick) goto EndSkill;
                yield return null;
            }

            remainedShot--;
            returnSkillState = PlayerController.PlayerState.Skill;
            onSkillStart?.Invoke();

            yield return new WaitForSeconds(pieceData.skillWindup);
            playerController.playerMovement.AddImpact(transform.forward, pieceData.skillDashForce, 10f);
            skillZone.EnableCaster(targetLayer, pieceData.skillDamage, pieceData.skillKnockbackForce, pieceData.skillStunTime);
            yield return new WaitForSeconds(0.1f);
            skillZone.DisableCaster();
            yield return new WaitForSeconds(pieceData.skillDelay);

            returnSkillState = PlayerController.PlayerState.AimingSkill;
            onSkillStart?.Invoke();

            yield return new WaitForSeconds(0.1f);
        }

    EndSkill:
        onSkillEnd?.Invoke();
    }

    private IEnumerator EnhancedSkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();
        
        yield return null;

        int remainedShot = 5;
        float timer = pieceData.enhancedSkillDashDuration;
        SetTimeScale(0.2f);

        while (remainedShot > 0 && playerController.playerState == PlayerController.PlayerState.AimingSkill)
        {
            while (!playerController.playerInput.mouseLeftClick)
            {
                timer -= Time.unscaledDeltaTime; 
                if (timer <= 0 || playerController.playerInput.mouseRightClick) goto EndEnhancedSkill;
                yield return null;
            }

            remainedShot--;
            returnSkillState = PlayerController.PlayerState.Skill;
            onSkillStart?.Invoke();

            yield return new WaitForSecondsRealtime(pieceData.enhancedSkillWindup);
            
            playerController.playerMovement.AddImpact(transform.forward, pieceData.enhancedSkillDashForce, 10f);
            enhancedSkillZone.EnableCaster(targetLayer, pieceData.enhancedSkillDamage, pieceData.enhancedSkillKnockbackForce, pieceData.enhancedSkillStunTime);
            
            yield return new WaitForSecondsRealtime(0.05f);
            enhancedSkillZone.DisableCaster();
            yield return new WaitForSecondsRealtime(pieceData.enhancedSkillDelay);

            returnSkillState = PlayerController.PlayerState.AimingSkill;
            onSkillStart?.Invoke();
            
            yield return new WaitForSecondsRealtime(0.1f);
        }

    EndEnhancedSkill:
        SetTimeScale(1f);
        onSkillEnd?.Invoke();
    }

    private void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
        // 고정 프레임 업데이트 간격도 조절해주어야 물리 연산이 부드럽습니다.
        Time.fixedDeltaTime = 0.02f * Time.timeScale; 
    }
}