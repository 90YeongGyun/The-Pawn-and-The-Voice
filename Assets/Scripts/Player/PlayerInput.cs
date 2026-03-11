using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private PlayerController playerController; //플레이어 컨트롤러
    public float horizontalInput { get; private set; } // 좌우 입력 (-1 = 좌, 0 = 정지, 1 = 우)
    public float verticalInput { get; private set; } // 상하 입력 (-1 = 하, 0 = 정지, 1 = 상)
    public Vector3 mousePosition { get; private set; } // 마우스 위치
    public bool mouseLeftClick { get; private set; } // 마우스 왼쪽 클릭

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        mousePosition = Input.mousePosition;
        mouseLeftClick = Input.GetMouseButtonDown(0);
    }
}
