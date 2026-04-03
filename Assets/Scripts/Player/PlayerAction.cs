using System.Collections;
using UnityEngine;

public class PlayerAction : MonoBehaviour
{
    [SerializeField] LayerMask targetLayer;
    private PlayerController playerController;
    private IPieceAction currentChessPieceAction;
    private PlayerChessPieceData currentChessPieceData;
    private float attackCooldown;
    private float skillCooldown;

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }

    public void SetChessPieceAction(IPieceAction pieceAction, PlayerChessPieceData pieceData)
    {
        currentChessPieceAction = pieceAction;
        currentChessPieceAction?.Initialize(playerController);
        currentChessPieceData = pieceData;
        attackCooldown = 0;
        skillCooldown = 0;
    }

    private void Update()
    {
        attackCooldown -= Time.deltaTime;
        skillCooldown -= Time.deltaTime;

        // 공격 로직 (기존과 동일)
        if (playerController.playerInput.mouseLeftClick && playerController.playerState == PlayerController.PlayerState.Idle && attackCooldown <= 0)
        {
            attackCooldown = currentChessPieceData.attackCooldown;
            currentChessPieceAction?.ExcuteAttack(
                targetLayer,
                onAttackStart: () =>
                {
                    playerController.SetPlayerState(PlayerController.PlayerState.Attack);
                },
                onAttackEnd: () =>
                {
                    playerController.SetPlayerState(PlayerController.PlayerState.Idle);
                }
            );
        }

        if (playerController.playerInput.mouseRightClick && playerController.playerState == PlayerController.PlayerState.Idle)
        {
            // 1. 일반 쿨타임이 돌았거나? OR 2. 현재 기물이 "나 지금 재시전 가능해!"라고 외친다면?
            bool canNormalSkill = skillCooldown <= 0f;
            bool canRecast = currentChessPieceAction != null && currentChessPieceAction.IsSkillRecastable;

            if (canNormalSkill || canRecast)
            {
                if (!canRecast) 
                {
                    skillCooldown = currentChessPieceData.skillCooldown;
                }

                currentChessPieceAction?.ExcuteSkill(
                    targetLayer,
                    onSkillStart: () =>
                    {
                        playerController.SetPlayerState(currentChessPieceAction.GetPlayerState());
                    },
                    onSkillEnd: () =>
                    {
                        playerController.SetPlayerState(PlayerController.PlayerState.Idle);
                    }
                );
            }
        }
    }
}
