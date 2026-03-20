using UnityEngine;

[CreateAssetMenu(fileName = "Chess Piece Data", menuName = "Chess Piece/New Piece Data")]
public class PlayerChessPieceData : ScriptableObject
{
    [Header("Attack Stat")]
    public float attackDamage;
    public float attackDelay;
    public float attackCooldown;
    public float attackWindup;
    public float attackKnockbackForce;
    public float attackDashForce;
    public float attackDashDuration;
    public float attackLength;
    public float attackRange;

    [Header("SKill Stat")]
    public float skillDamage;
    public float skillDelay;
    public float skillCooldown;
    public float skillWindup;
    public float skillKnockbackForce;
    public float skillDashForce;
    public float skillDashDuration;
    public float skillLength;
    public float skillRange;

    [Header("Movement Stat")]
    public float moveSpeed;

    [Header("Promotion Stat")]
    public float promotionCooldown;
    public float promotionDuration;
}