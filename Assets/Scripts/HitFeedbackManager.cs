using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class HitFeedbackManager : MonoBehaviour
{
    public static HitFeedbackManager Instance { get; private set; }

    [Header("Hit Stop")]
    [SerializeField] private float defaultHitStopDuration = 0.05f;

    [Header("Camera Shake")]
    private CinemachineImpulseSource impulseSource;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    public void PlayHitFeedback(Vector3 hitPosition, float shakeForce = 1f)
    {
        StopAllCoroutines();
        StartCoroutine(HitStopRoutine(defaultHitStopDuration));

        if (impulseSource != null)
        {
            impulseSource.GenerateImpulse(Vector3.one * shakeForce);
        }
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration); 
        Time.timeScale = 1f;
    }
}