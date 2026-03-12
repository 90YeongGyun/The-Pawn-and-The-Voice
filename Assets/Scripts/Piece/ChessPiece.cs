using UnityEngine;

[CreateAssetMenu(fileName = "Chess Piece Data", menuName = "Chess Piece/New Piece Data")]
public class ChessPiece : ScriptableObject
{
    [Header("Piece Information")]
    public string pieceName;

    [Header("Attack Stat")]
    public float attackDamage;
    public float attackCooldown;
    public float attackNuckbackForce;
    public float attackDashForce;
    public float attackLength;
    public float attackRange;
    public AttackShape attackShape;
}

public enum AttackShape
{
    Ragtangle,
    Circle
}