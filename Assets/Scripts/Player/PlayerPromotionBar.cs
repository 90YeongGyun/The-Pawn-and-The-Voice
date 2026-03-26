using UnityEngine;
using UnityEngine.UI;

public class PlayerPromotionBar : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Image bishopPromotionFill;
    [SerializeField] private Image knightPromotionFill;
    [SerializeField] private Image rookPromotionFill;
    [SerializeField] private Image queenPromotionFill;
    [SerializeField] private Image promotionDurationFill;
    private float targetFillAmount = 1f;
    private PlayerController playerController;

    public void Initialize(PlayerController pc)
    {
        playerController = pc;
    }
    
    void Start()
    {
        bishopPromotionFill.fillAmount = 1f;
        knightPromotionFill.fillAmount = 1f;
        rookPromotionFill.fillAmount = 1f;
        queenPromotionFill.fillAmount = 1f;
    }

    public void UpdateCooldownBar(float[] currentPromotionCooldown, float[] promotionCooldown)
    {
        targetFillAmount = 1f - Mathf.Clamp01(currentPromotionCooldown[1] / promotionCooldown[1]);
        bishopPromotionFill.fillAmount = targetFillAmount;
        targetFillAmount = 1f - Mathf.Clamp01(currentPromotionCooldown[2] / promotionCooldown[2]);
        knightPromotionFill.fillAmount = targetFillAmount;
        targetFillAmount = 1f - Mathf.Clamp01(currentPromotionCooldown[3] / promotionCooldown[3]);
        rookPromotionFill.fillAmount = targetFillAmount;
        targetFillAmount = 1f - Mathf.Clamp01(currentPromotionCooldown[4] / promotionCooldown[4]);
        queenPromotionFill.fillAmount = targetFillAmount;
    }

    public void UpdateDurationBar(float currentDuration, float duration)
    {
        promotionDurationFill.fillAmount = Mathf.Clamp01(currentDuration / duration);
    }
}
