using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public PlayerInput playerInput { get; private set; }
    public PlayerMovement playerMovement { get; private set; }
    public PlayerAction playerAction { get; private set; }
    public PlayerPromotion playerPromotion { get; private set; }
    public Rigidbody playerRigidbody { get; private set; }
    public PlayerState playerState { get; private set; }
    public IPieceAction playerChessPieceAction { get; private set; }

    private void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody>();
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

    // Update is called once per frame
    private void Update()
    {

    }

    public void SetChessPiece(IPieceAction chessPieceAction, PlayerChessPieceData chessPieceData)
    {
        playerChessPieceAction = chessPieceAction;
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
        Damaged
    }
}
