using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

public class DamageCaster : MonoBehaviour
{
    [SerializeField] private bool isSingleTarget;
    [SerializeField] private bool isRadialAttack;
    [SerializeField] private bool isPullingAttack;
    [SerializeField] private bool isFalloffAttack;
    private float attackDamage;
    private float knockbackForce;
    private float stunTime;
    private bool isCasting;
    private HashSet<Collider> alreadyHitTargets = new HashSet<Collider>();
    private Vector3 pushDirection;
    private LayerMask targetLayer;
    private BoxCollider box;
    private CapsuleCollider capsule;

    public void EnableCaster(LayerMask layer, float damage, float force, float stun)
    {
        pushDirection = transform.forward;
        attackDamage = damage;
        knockbackForce = force;
        stunTime = stun;
        targetLayer = layer;
        gameObject.SetActive(true);

        isCasting = true;

        alreadyHitTargets.Clear();
    }

    public void DisableCaster()
    {
        isCasting = false;
        gameObject.SetActive(false);
    }

    private void Start()
    {
        box = GetComponent<BoxCollider>();
        capsule = GetComponent<CapsuleCollider>();
    }

    private void FixedUpdate()
    {
        if (!isCasting) return;

        if (box != null)
        {
            ScanBox(box);        
        }
        else if (capsule != null)
        {
            ScanCapsule(capsule);
        }
    }

    private void ScanBox(BoxCollider box)
    {
        Vector3 worldCenter = transform.TransformPoint(box.center);
        Vector3 halfExtents = Vector3.Scale(box.size, transform.lossyScale) * 0.5f;

        Collider[] hitColliders = Physics.OverlapBox(
            worldCenter, 
            halfExtents, 
            transform.rotation, 
            targetLayer
        );

        if (hitColliders.Length == 0) return;

        var sortedHits = hitColliders
            .OrderBy(col => -Vector3.Distance(transform.position, col.transform.position))
            .ToList();

        if (isSingleTarget)
        {
            if (!alreadyHitTargets.Contains(sortedHits[0]))
            {
                ApplyDamage(sortedHits[0], attackDamage, knockbackForce, stunTime);
                alreadyHitTargets.Add(sortedHits[0]);
                isCasting = false;
            }
        }
        else
        {
            foreach (var hit in sortedHits)
            {
                if (!alreadyHitTargets.Contains(hit))
                {
                    ApplyDamage(hit, attackDamage, knockbackForce, stunTime);
                    alreadyHitTargets.Add(hit);
                }
            }
        }
    }

    private void ScanCapsule(CapsuleCollider capsule)
    {
        float worldRadius = capsule.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.z);
        float halfHeight = Mathf.Max(0, (capsule.height * 0.5f) - capsule.radius);
        
        Vector3 direction = Vector3.up;
        if (capsule.direction == 0)
        {
            direction = Vector3.right;
        }
        else if (capsule.direction == 2)
        {
            direction = Vector3.forward;
        }
        
        Vector3 localPoint0 = capsule.center + (direction * halfHeight);
        Vector3 localPoint1 = capsule.center - (direction * halfHeight);
        
        Vector3 worldPoint0 = transform.TransformPoint(localPoint0);
        Vector3 worldPoint1 = transform.TransformPoint(localPoint1);

        Collider[] hits = Physics.OverlapCapsule(worldPoint0, worldPoint1, worldRadius, targetLayer);

        foreach (var hit in hits)
        {
            if (!alreadyHitTargets.Contains(hit))
            {
                float damageDistance = Vector3.Distance(transform.position, hit.transform.position);
                float damageRatio = 1f;
                
                if (isFalloffAttack)
                {
                    float maxRange = capsule.bounds.extents.magnitude;
                    damageRatio = 1f - Mathf.Clamp01(damageDistance / maxRange);
                }
                
                ApplyDamage(hit, attackDamage * damageRatio, knockbackForce, stunTime);
                alreadyHitTargets.Add(hit);
            }
        }
    }

    private void ApplyDamage(Collider collider, float attackDamage, float knockbackForce, float stunTime)
    {
        IDamageable target = collider.GetComponent<IDamageable>();

        if (target != null)
        {
            if (isRadialAttack)
            {
                pushDirection = (collider.transform.position - transform.position).normalized;
            }
            else if (isPullingAttack)
            {
                pushDirection = (transform.position - collider.transform.position).normalized;
            }

            pushDirection.y = 0;

            target.OnDamage(pushDirection, attackDamage, knockbackForce, stunTime);
        }
    }
}
