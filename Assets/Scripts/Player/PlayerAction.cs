using UnityEngine;

public class PlayerAction : MonoBehaviour
{
    [SerializeField] private float attackDamage;
    private PlayerController playerController;

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }

    void Start()
    {
        
    }

    void Update()
    {
        if(playerController.playerInput.mouseLeftClick) Debug.Log("Action!");
    }
}
