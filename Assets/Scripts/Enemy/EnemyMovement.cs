using UnityEngine;
using System.Collections;

public class EnemyMovement : MonoBehaviour
{
    private EnemyController enemyController;
    private Coroutine impactCoroutine;

    public void Initialize(EnemyController ec)
    {
        enemyController = ec;
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void AddImpact(Vector3 direction, float force, float drag)
    {
        enemyController.enemyNavAgent.enabled = false;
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
            if (enemyController.enemyCharacterController.enabled)
            {
                enemyController.enemyCharacterController.Move(velocity * Time.deltaTime);
            }
            velocity = Vector3.Lerp(velocity, Vector3.zero, drag * Time.deltaTime);

            yield return null;
        }
        enemyController.enemyNavAgent.enabled = true;

        impactCoroutine = null;
    }
}
