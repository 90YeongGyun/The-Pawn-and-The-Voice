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
    private float skillRemainedDuration;
    public bool IsSkillRecastable => false;

    private void Awake()
    {
        attackZone.DisableCaster();
    }

    private void Update()
    {
        skillRemainedDuration -= Time.deltaTime;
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
        yield return new WaitUntil(() => playerController.playerInput.mouseLeftClick || playerController.playerInput.mouseRightClick);

        int remainedShot = 5;

        while (remainedShot > 0 && playerController.playerState == PlayerController.PlayerState.AimingSkill && skillRemainedDuration >= 0)
        {
            yield return new WaitUntil(() => playerController.playerInput.mouseLeftClick || playerController.playerInput.mouseRightClick);

            if (playerController.playerInput.mouseRightClick)
            {
                Debug.Log("스킬 취소!");
                break;
            }

            remainedShot--;

            returnSkillState = PlayerController.PlayerState.Skill;
            onSkillStart?.Invoke();

            yield return new WaitForSeconds(pieceData.skillWindup);
            playerController.playerMovement.AddImpact(transform.forward, pieceData.skillDashForce, 10f);
            skillZone.EnableCaster(targetLayer, pieceData.skillDamage, pieceData.skillKnockbackForce, pieceData.skillStunTime);
            yield return new WaitForSeconds(pieceData.skillDashDuration);
            skillZone.DisableCaster();
            yield return new WaitForSeconds(pieceData.skillDelay);

            returnSkillState = PlayerController.PlayerState.AimingSkill;
            onSkillStart?.Invoke();
        }

        onSkillEnd?.Invoke();
    }

    private IEnumerator EnhancedSkillRoutine(LayerMask targetLayer, Action onSkillStart, Action onSkillEnd)
    {
        onSkillStart?.Invoke();
        yield return new WaitUntil(() => playerController.playerInput.mouseLeftClick || playerController.playerInput.mouseRightClick);

        int remainedShot = 5;

        SetTimeScale(0.2f);

        while (remainedShot > 0 && playerController.playerState == PlayerController.PlayerState.AimingSkill)
        {
            yield return new WaitUntil(() => playerController.playerInput.mouseLeftClick || playerController.playerInput.mouseRightClick);

            if (playerController.playerInput.mouseRightClick)
            {
                Debug.Log("스킬 취소!");
                break;
            }

            remainedShot--;

            returnSkillState = PlayerController.PlayerState.Skill;
            onSkillStart?.Invoke();

            yield return new WaitForSeconds(pieceData.enhancedSkillWindup);
            playerController.playerMovement.AddImpact(transform.forward, pieceData.enhancedSkillDashForce, 10f);
            enhancedSkillZone.EnableCaster(targetLayer, pieceData.enhancedSkillDamage, pieceData.enhancedSkillKnockbackForce, pieceData.enhancedSkillStunTime);
            yield return new WaitForSeconds(pieceData.enhancedSkillDashDuration);
            enhancedSkillZone.DisableCaster();
            yield return new WaitForSeconds(pieceData.enhancedSkillDelay);

            returnSkillState = PlayerController.PlayerState.AimingSkill;
            onSkillStart?.Invoke();
        }

        SetTimeScale(1f);

        onSkillEnd?.Invoke();
    }

    private void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale; 
    }
}