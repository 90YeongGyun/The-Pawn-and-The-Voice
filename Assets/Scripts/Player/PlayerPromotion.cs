using UnityEngine;

public class PlayerPromotion : MonoBehaviour
{
    [SerializeField] ChessPiece chessPiece;
    private PlayerController playerController;
    private int currentPieceIndex = 0;
    private int targetPieceIndex = 0;

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }

    private void Start()
    {
        playerController.playerAction.SetChessPiece(chessPiece);
    }

    private void Update()
    {
        if (playerController.playerInput.promotionInput > -1)
        {
            Debug.Log($"From {currentPieceIndex} to {playerController.playerInput.promotionInput} Promotion!");
            currentPieceIndex = playerController.playerInput.promotionInput;
        }     
    }
}
