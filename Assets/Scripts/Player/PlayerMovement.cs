using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private PlayerController playerController; //플레이어 컨트롤러
    private PlayerChessPieceData currentChessPieceData; // 이동 속도 데이터 확인 SO
    private Coroutine impactCoroutine;

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }

    public void SetChessPieceData(PlayerChessPieceData chessPieceData)
    {
        currentChessPieceData = chessPieceData;
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        if (playerController.playerState == PlayerController.PlayerState.Idle)
        {
            Move();
            Rotate();
        }
        else if (playerController.playerState == PlayerController.PlayerState.AimingSkill)
        {
            Rotate();
        }
    }

    private void Move()
    {
        Vector3 movement = new Vector3(playerController.playerInput.horizontalInput, 0, playerController.playerInput.verticalInput).normalized;
        playerController.playerCharacterController.Move(movement * currentChessPieceData.moveSpeed * Time.deltaTime);
    }

    private void Rotate()
    {
        Ray ray = Camera.main.ScreenPointToRay(playerController.playerInput.mousePosition);
        Plane plane = new Plane(Vector3.up, Vector3.up);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 direction = ray.GetPoint(distance) - transform.position;
            transform.rotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        }
    }

    public void AddImpact(Vector3 direction, float force, float drag)
    {
        direction.y = 0;
        Vector3 impactVelocity = direction * force;

        if (impactCoroutine != null)
        {
            StopCoroutine(impactCoroutine);
        }

        impactCoroutine = StartCoroutine(ImpactCoroutine(impactVelocity, drag));
    }

    private IEnumerator ImpactCoroutine(Vector3 velocity, float drag)
    {
        while (velocity.magnitude > 0.2f)
        {
            if (playerController.playerCharacterController.enabled)
            {
                playerController.playerCharacterController.Move(velocity * Time.deltaTime);
            }
            velocity = Vector3.Lerp(velocity, Vector3.zero, drag * Time.deltaTime);

            yield return null;
        }

        impactCoroutine = null;
    }
}
