using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private PlayerController playerController; //플레이어 컨트롤러
    public float horizontalInput { get; private set; } // 좌우 입력 (-1 = 좌, 0 = 정지, 1 = 우)
    public float verticalInput { get; private set; } // 상하 입력 (-1 = 하, 0 = 정지, 1 = 상)
    public Vector3 mousePosition { get; private set; } // 마우스 위치
    public bool mouseLeftClick { get; private set; } // 마우스 왼쪽 클릭
    public bool mouseLeftClickSustain { get; private set; } // 마우스 왼쪽 클릭 유지
    public bool mouseLeftClickRelease { get; private set; } // 마우스 왼쪽 클릭 놓음
    public bool mouseRightClick { get; private set; } // 마우스 오른쪽 클릭
    public int promotionInput { get; private set; } // 프로모션 숫자 입력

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
        mouseLeftClickSustain = Input.GetMouseButton(0);
        mouseLeftClickRelease = Input.GetMouseButtonUp(0);
        mouseRightClick = Input.GetMouseButtonDown(1);
        
        promotionInput = -1;
        if (Input.GetKeyDown(KeyCode.Alpha1)) promotionInput = 0;
        else if (Input.GetKeyDown(KeyCode.Alpha2)) promotionInput = 1;
        else if (Input.GetKeyDown(KeyCode.Alpha3)) promotionInput = 2;
        else if (Input.GetKeyDown(KeyCode.Alpha4)) promotionInput = 3;
        else if (Input.GetKeyDown(KeyCode.Alpha5)) promotionInput = 4;
        else if (Input.GetKeyDown(KeyCode.Alpha6)) promotionInput = 5;
    }
}
