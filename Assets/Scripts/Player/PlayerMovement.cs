using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private PlayerController playerController; //플레이어 컨트롤러
    [SerializeField] private float moveSpeed = 5f; //이동 속도
    [SerializeField] private float turnSpeed = 5f; //회전 속도

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        Move();
        Rotate();
    }

    private void Move()
    {
        Vector3 movement = new Vector3(playerController.playerInput.horizontalInput, 0, playerController.playerInput.verticalInput).normalized;
        transform.position += movement * moveSpeed * Time.deltaTime;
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
}
