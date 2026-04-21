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
    private float skillRemainedDuration; // 로컬 변수로 활용
    public bool IsSkillRecastable => false;

    private void Awake() => attackZone.DisableCaster();

    // Update에서의 타이머 제거 (코루틴 내에서 관리 권장)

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

    // --- 기본 공격 루틴 (동일) ---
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

    // --- 일반 스킬 루틴 (타이머 및 입력 수정) ---
    private IEnumerator SkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();
        
        int remainedShot = 5;
        float timer = pieceData.skillDashDuration;

        while (remainedShot > 0 && playerController.playerState == PlayerController.PlayerState.AimingSkill)
        {
            // ⭐️ 타이머 깎으면서 클릭 대기
            while (!playerController.playerInput.mouseLeftClick)
            {
                timer -= Time.deltaTime;
                if (timer <= 0 || playerController.playerInput.mouseRightClick) goto EndSkill;
                yield return null;
            }

            remainedShot--;
            returnSkillState = PlayerController.PlayerState.Skill;
            onSkillStart?.Invoke(); // 발사 애니메이션

            yield return new WaitForSeconds(pieceData.skillWindup);
            playerController.playerMovement.AddImpact(transform.forward, pieceData.skillDashForce, 10f);
            skillZone.EnableCaster(targetLayer, pieceData.skillDamage, pieceData.skillKnockbackForce, pieceData.skillStunTime);
            yield return new WaitForSeconds(0.1f);
            skillZone.DisableCaster();
            yield return new WaitForSeconds(pieceData.skillDelay);

            returnSkillState = PlayerController.PlayerState.AimingSkill;
            onSkillStart?.Invoke(); // 조준 애니메이션으로 복귀

            // 클릭 연타 방지: 버튼을 뗄 때까지 잠시 대기
            yield return new WaitForSeconds(0.1f);
        }

    EndSkill:
        onSkillEnd?.Invoke();
    }

    // --- 강화 스킬 루틴 (불릿 타임 최적화) ---
    private IEnumerator EnhancedSkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();
        
        int remainedShot = 5;
        float timer = pieceData.enhancedSkillDashDuration;

        SetTimeScale(0.2f); // ⭐️ 슬로우 모션 시작

        while (remainedShot > 0 && playerController.playerState == PlayerController.PlayerState.AimingSkill)
        {
            // ⭐️ 슬로우 모션 중에는 unscaledDeltaTime 사용 필수!
            while (!playerController.playerInput.mouseLeftClick)
            {
                timer -= Time.unscaledDeltaTime; 
                if (timer <= 0 || playerController.playerInput.mouseRightClick) goto EndEnhancedSkill;
                yield return null;
            }

            remainedShot--;
            returnSkillState = PlayerController.PlayerState.Skill;
            onSkillStart?.Invoke();

            // ⭐️ 발사 순간은 답답하지 않게 Realtime(현실시간) 기준으로 대기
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
        SetTimeScale(1f); // ⭐️ 반드시 시간 복구
        onSkillEnd?.Invoke();
    }

    private void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
        // 고정 프레임 업데이트 간격도 조절해주어야 물리 연산이 부드럽습니다.
        Time.fixedDeltaTime = 0.02f * Time.timeScale; 
    }
}