using UnityEngine;
using System.Collections;

public class PlayerPawnDecoy : MonoBehaviour
{
    [SerializeField] private DamageCaster skillZone;
    public CharacterController characterController { get; private set; }
    private Coroutine impactCoroutine;


    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    public void DecoyDash(LayerMask targetLayer, float dashWindup, float dashForce, float dashDamage, float dashKnockbackForce, float dashDuration, float dashDelay, float stunTime)
    {
        StartCoroutine(DashCoroutine(targetLayer, transform.forward, dashWindup, dashForce, dashDamage, dashKnockbackForce, dashDuration, dashDelay, stunTime));
    }

    public IEnumerator DashCoroutine(LayerMask targetLayer, Vector3 dashDirection, float dashWindup, float dashForce, float dashDamage, float dashKnockbackForce, float dashDuration, float dashDelay, float stunTime)
    {
        yield return new WaitForSeconds(dashWindup);
        AddImpact(dashDirection, dashForce, 10f);
        skillZone.EnableCaster(targetLayer, dashDamage, dashKnockbackForce, stunTime);
        yield return new WaitForSeconds(dashDuration);
        skillZone.DisableCaster();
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
            characterController.Move(velocity * Time.deltaTime);

            velocity = Vector3.Lerp(velocity, Vector3.zero, drag * Time.deltaTime);

            yield return null;
        }

        impactCoroutine = null;
    }
}
