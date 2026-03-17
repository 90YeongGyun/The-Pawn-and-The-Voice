using UnityEngine;

public class DamageCaster : MonoBehaviour
{
    private float attackDamage;
    private float nuckbackForce;
    private Vector3 pushDirection;
    
    public void EnableCaster(Vector3 dir, float damage, float force)
    {
        pushDirection = dir;
        attackDamage = damage;
        nuckbackForce = force;
        gameObject.SetActive(true);
    }

    public void DisableCaster()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        IDamageable target = other.GetComponent<IDamageable>();
        if (target != null)
        {
            target.OnDamage(pushDirection, attackDamage, nuckbackForce);
        }
    }
}
