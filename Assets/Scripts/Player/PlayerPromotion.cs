using UnityEngine;

public class PlayerPromotion : MonoBehaviour
{
    [SerializeField] private GameObject[] chessPieces = new GameObject[6];
    [SerializeField] private PlayerChessPieceData[] playerChessPieceDatas = new PlayerChessPieceData[6];
    private GameObject currentChessPiece;
    private PlayerChessPieceData currentChessPieceData;
    private IPieceAction currentChessPieceAction;
    private PlayerController playerController;
    private int currentPieceIndex = 0;
    private int targetPieceIndex = 0;
    private float promotionDuration = 0f;
    private float[] promotionCooldowns = new float[6];

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }

    private void Start()
    {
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
        else if (targetPieceIndex > 0 && promotionCooldowns[targetPieceIndex] <= 0 && currentPieceIndex != targetPieceIndex && playerController.playerState == PlayerController.PlayerState.Idle)
        {
            Debug.Log($"From {currentPieceIndex} to {targetPieceIndex} Promotion!");
            Promote(targetPieceIndex);
        }
    }

    private void ManageTime()
    {
        for (int i = 0; i < promotionCooldowns.Length; i++)
        {
            promotionCooldowns[i] -= Time.deltaTime;
        }
        promotionDuration -= Time.deltaTime;
    }

    private void Promote(int targetPieceIndex)
    {
        foreach (GameObject piece in chessPieces)
        {
            piece.SetActive(false);
        }

        currentPieceIndex = targetPieceIndex;

        promotionCooldowns[currentPieceIndex] = playerChessPieceDatas[currentPieceIndex].promotionCooldown;
        promotionDuration = playerChessPieceDatas[currentPieceIndex].promotionDuration;

        currentChessPieceData = playerChessPieceDatas[currentPieceIndex];
        currentChessPiece = chessPieces[currentPieceIndex];
        currentChessPiece.SetActive(true);

        currentChessPieceAction = currentChessPiece.GetComponent<IPieceAction>();

        playerController.SetChessPiece(currentChessPieceAction, currentChessPieceData);
    }
}
