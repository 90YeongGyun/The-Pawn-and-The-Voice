using UnityEngine;

public interface IDamageable
{
    void OnDamage(Vector3 pushDirection, float attackDamage, float nuckbackForce);
}