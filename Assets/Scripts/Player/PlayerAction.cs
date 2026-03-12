using System.Collections;
using UnityEngine;

public class PlayerAction : MonoBehaviour
{
    [SerializeField] private float attackDamage;
    [SerializeField] private GameObject[] attackRanges = new GameObject[2];
    private PlayerController playerController;
    private ChessPiece currentChessPieceData;
    private float timeAfterLastAttack = 0f;
    public const int Ragtangle = 0;
    public const int Circle = 1;

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }

    public void SetChessPiece(ChessPiece chessPiece)
    {
        currentChessPieceData = chessPiece;
    }

    private void Start()
    {

    }

    private void Update()
    {
        if (timeAfterLastAttack < currentChessPieceData.attackCooldown){
            timeAfterLastAttack += Time.deltaTime;
        }

        if (playerController.playerInput.mouseLeftClick && IsAbleToAttack())
        {
            Debug.Log("Attack!");
            PerformAttack();            
        } 
    }

    private bool IsAbleToAttack()
    {
        return timeAfterLastAttack >= currentChessPieceData.attackCooldown;
    }

    private void PerformAttack()
    {
        StartCoroutine(ShowAttackRange());
        StartCoroutine(Dash());
        timeAfterLastAttack = 0f;
    }

    IEnumerator Dash()
    {
        playerController.playerRigidbody.AddForce(transform.forward * currentChessPieceData.attackDashForce, ForceMode.Impulse);
        yield return new WaitForSeconds(0.1f);
        playerController.playerRigidbody.linearVelocity = Vector3.zero;
    }

    IEnumerator ShowAttackRange()
    {   
        switch (currentChessPieceData.attackShape)
        {
            case AttackShape.Ragtangle:
                attackRanges[0].SetActive(true);
                break;
            case AttackShape.Circle:
                attackRanges[1].SetActive(true);
                break;
        }

        yield return new WaitForSeconds(0.05f);

        foreach (GameObject attackRange in attackRanges)
        {
            attackRange.SetActive(false);
        }
    }
}
