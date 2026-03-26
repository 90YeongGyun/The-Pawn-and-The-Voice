using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour, IDamageable
{
    [SerializeField] private float healthPoint;
    [SerializeField] private GameObject damagedZone;
    public PlayerInput playerInput { get; private set; }
    public PlayerMovement playerMovement { get; private set; }
    public PlayerAction playerAction { get; private set; }
    public PlayerPromotion playerPromotion { get; private set; }
    public CharacterController playerCharacterController { get; private set; }
    public PlayerState playerState { get; private set; }
    public PieceState playerPieceState { get; private set; }
    public IPieceAction playerChessPieceAction { get; private set; }
    public PlayerPromotionBar playerPromotionBar { get; private set; }

    private void Awake()
    {
        playerCharacterController = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        playerMovement = GetComponent<PlayerMovement>();
        playerAction = GetComponent<PlayerAction>();
        playerPromotion = GetComponent<PlayerPromotion>();
        playerPromotionBar = GetComponent<PlayerPromotionBar>();

        playerInput.Initialize(this);
        playerMovement.Initialize(this);
        playerAction.Initialize(this);
        playerPromotion.Initialize(this);
        playerPromotionBar.Initialize(this);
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
    
    public void OnDamage(Vector3 pushDirection, float attackDamage, float knockbackForce)
    {
        healthPoint -= attackDamage;
        Debug.Log($"{healthPoint} is remained");

        playerState = PlayerState.Hit;

        StartCoroutine(DShowDamaged());
        if (healthPoint <= 0)
        {
            Debug.Log("Die!");
            return;
        }

        playerMovement.AddImpact(pushDirection, knockbackForce, 10f);

    }

    private IEnumerator DShowDamaged()
    {
        damagedZone.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        damagedZone.SetActive(false);
        playerState = PlayerState.Idle;
    }

    public enum PlayerState
    {
        Idle,
        Attack,
        Skill,
        AimingSkill,
        Hit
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
