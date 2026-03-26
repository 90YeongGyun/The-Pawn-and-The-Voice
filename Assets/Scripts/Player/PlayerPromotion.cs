using UnityEngine;

public class PlayerPromotion : MonoBehaviour
{
    [SerializeField] private GameObject[] chessPieces = new GameObject[6];
    [SerializeField] private PlayerChessPieceData[] playerChessPieceDatas = new PlayerChessPieceData[6];
    private GameObject currentChessPiece;
    private PlayerChessPieceData currentChessPieceData;
    private IPieceAction currentChessPieceAction;
    private PlayerController playerController;
    private PlayerController.PieceState pieceState;
    private int currentPieceIndex = 0;
    private int targetPieceIndex = 0;
    private float promotionDuration = 0f;
    private float[] currentPromotionCooldowns = new float[6];
    private float[] promotionCooldowns = new float[6];

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }

    private void Start()
    {
        for (int i = 0; i < promotionCooldowns.Length; i++)
        {
            promotionCooldowns[i] = playerChessPieceDatas[i].promotionCooldown;
        }
        Promote(0);
    }

    private void Update()
    {
        ManageTime();

        targetPieceIndex = playerController.playerInput.promotionInput;
        if ((targetPieceIndex == 0 || promotionDuration <= 0) && currentPieceIndex != 0 && playerController.playerState == PlayerController.PlayerState.Idle)
        {
            Promote(0);
        }
        else if (targetPieceIndex > 0 && currentPromotionCooldowns[targetPieceIndex] <= 0 && currentPieceIndex != targetPieceIndex && playerController.playerState == PlayerController.PlayerState.Idle)
        {
            Debug.Log($"From {currentPieceIndex} to {targetPieceIndex} Promotion!");
            Promote(targetPieceIndex);
        }
    }

    private void ManageTime()
    {
        for (int i = 0; i < currentPromotionCooldowns.Length; i++)
        {
            currentPromotionCooldowns[i] -= Time.deltaTime;
            playerController.playerPromotionBar.UpdateCooldownBar(currentPromotionCooldowns, promotionCooldowns);
        }

        promotionDuration -= Time.deltaTime;
        playerController.playerPromotionBar.UpdateDurationBar(promotionDuration, currentChessPieceData.promotionDuration);
    }

    private void Promote(int targetPieceIndex)
    {
        foreach (GameObject piece in chessPieces)
        {
            piece.SetActive(false);
        }

        currentPieceIndex = targetPieceIndex;

        currentPromotionCooldowns[currentPieceIndex] = playerChessPieceDatas[currentPieceIndex].promotionCooldown;
        promotionDuration = playerChessPieceDatas[currentPieceIndex].promotionDuration;

        currentChessPieceData = playerChessPieceDatas[currentPieceIndex];
        currentChessPiece = chessPieces[currentPieceIndex];
        currentChessPiece.SetActive(true);

        currentChessPieceAction = currentChessPiece.GetComponent<IPieceAction>();

        switch (currentPieceIndex)
        {
            case 0:
                pieceState = PlayerController.PieceState.Pawn;
                break;
            case 1:
                pieceState = PlayerController.PieceState.Bishop;
                break;
            case 2:
                pieceState = PlayerController.PieceState.Knight;
                break;
            case 3:
                pieceState = PlayerController.PieceState.Rook;
                break;
            case 4:
                pieceState = PlayerController.PieceState.Queen;
                break;
            case 5:
                pieceState = PlayerController.PieceState.King;
                break;
        }

        playerController.SetChessPiece(currentChessPieceAction, currentChessPieceData, pieceState);
    }

    public void SacrificeCurrentPiece()
    {
        promotionDuration = 0f;
    }
}
