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

        if (playerController.playerInput.mouseRightClick && playerController.playerState == PlayerController.PlayerState.Idle && skillCooldown <= 0)
        {
            skillCooldown = currentChessPieceData.skillCooldown;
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
