using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public PlayerInput playerInput { get; private set; }
    public PlayerMovement playerMovement { get; private set; }
    public PlayerAction playerAction { get; private set; }
    public PlayerPromotion playerPromotion { get; private set; }
    public CharacterController playerCharacterController { get; private set; }
    public PlayerState playerState { get; private set; }
    public PieceState playerPieceState { get; private set; }
    public IPieceAction playerChessPieceAction { get; private set; }

    private void Awake()
    {
        playerCharacterController = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        playerMovement = GetComponent<PlayerMovement>();
        playerAction = GetComponent<PlayerAction>();
        playerPromotion = GetComponent<PlayerPromotion>();

        playerInput.Initialize(this);
        playerMovement.Initialize(this);
        playerAction.Initialize(this);
        playerPromotion.Initialize(this);
    }

    private void Start()
    {

    }

    private void Update()
    {

    }

    public void SetChessPiece(IPieceAction chessPieceAction, PlayerChessPieceData chessPieceData, PieceState pieceState)
    {
        playerPieceState = pieceState;
        playerAction.SetChessPieceAction(chessPieceAction, chessPieceData);
        playerMovement.SetChessPieceData(chessPieceData);
    }

    public PlayerState SetPlayerState(PlayerState state)
    {
        return playerState = state;
    }

    public enum PlayerState
    {
        Idle,
        Attack,
        Skill,
        AimingSkill,
        Damaged
    }

    public enum PieceState
    {
        Pawn,
        Bishop,
        Knight,
        Rook,
        Queen,
        King
    }
}
