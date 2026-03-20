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

    // Update is called once per frame
    void Update()
    {
        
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
            enemyController.enemyCharacterController.Move(velocity * Time.deltaTime);

            velocity = Vector3.Lerp(velocity, Vector3.zero, drag * Time.deltaTime);

            yield return null;
        }

        impactCoroutine = null;
    }
}
