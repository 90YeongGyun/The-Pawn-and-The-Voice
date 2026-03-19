using System.Collections;
using UnityEngine;

public class PlayerAction : MonoBehaviour
{
    [SerializeField] LayerMask targetLayer;
    private PlayerController playerController;
    private IPieceAction currentChessPieceAction;

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }

    public void SetChessPieceAction(IPieceAction pieceAction)
    {
        currentChessPieceAction = pieceAction;
        currentChessPieceAction?.Initialize(playerController);
    }

    private void Update()
    {
        if (playerController.playerInput.mouseLeftClick && playerController.playerState == PlayerController.PlayerState.Idle)
        {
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
            currentChessPieceAction?.ExcuteSkill(
                targetLayer,
                onSkillStart: () =>
                {
                    playerController.SetPlayerState(PlayerController.PlayerState.Skill);
                },
                onSkillEnd: () =>
                {
                    playerController.SetPlayerState(PlayerController.PlayerState.Idle);
                }
            );
        }
    }
}
