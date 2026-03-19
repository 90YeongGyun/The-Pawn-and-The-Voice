using UnityEngine;

[CreateAssetMenu(fileName = "Chess Piece Data", menuName = "Chess Piece/New Piece Data")]
public class PlayerChessPieceData : ScriptableObject
{
    [Header("Attack Stat")]
    public float attackDamage;
    public float attackCooldown;
    public float attackWindup;
    public float attackNuckbackForce;
    public float attackDashForce;
    public float attackDashDuration;
    public float attackLength;
    public float attackRange;

    [Header("Movement Stat")]
    public float moveSpeed;

    [Header("Promotion Stat")]
    public float promotionCooldown;
    public float promotionDuration;
}