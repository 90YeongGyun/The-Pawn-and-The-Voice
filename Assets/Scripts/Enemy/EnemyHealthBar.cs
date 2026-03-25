using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Image healthFill;
    [SerializeField] private Image catchupFill;

    [Header("Settings")]
    [SerializeField] private float catchupSpeed = 5f;

    private float targetFillAmount = 1f;

    private void Start()
    {
        healthFill.fillAmount = 1f;
        catchupFill.fillAmount = 1f;
    }

    public void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        if (maxHealth <= 0) return;

        targetFillAmount = Mathf.Clamp01(currentHealth / maxHealth);
        healthFill.fillAmount = targetFillAmount;
    }

    private void LateUpdate()
    {
        healthFill.transform.forward = Vector3.down;
        catchupFill.transform.forward = Vector3.down;

        if (catchupFill.fillAmount > targetFillAmount)
        {
            catchupFill.fillAmount = Mathf.Lerp(catchupFill.fillAmount, targetFillAmount, Time.deltaTime * catchupSpeed);
        }
    }
}
