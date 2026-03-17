using System.Collections;
using UnityEngine;

public class PlayerAction : MonoBehaviour
{
    private PlayerController playerController;
    private IPieceAction currentChessPieceAction;

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }

    private void Start()
    {

    }

    private void Update()
    {
        currentChessPieceAction = playerController.playerChessPieceAction;

        if (playerController.playerInput.mouseLeftClick && playerController.playerState == PlayerController.PlayerState.Idle)
        {
            currentChessPieceAction?.ExcuteAttack(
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
    }
}
