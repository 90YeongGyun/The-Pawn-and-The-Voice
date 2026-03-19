using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] private float healthPoint = 30;

    private void Awake()
    {

    }

    private void Start()
    {

    }

    private void Update()
    {
        
    }

    public void OnDamage(Vector3 pushDirection, float attackDamage, float nuckbackForce)
    {
        healthPoint -= attackDamage;
        Debug.Log($"{healthPoint} is remained");

        if (healthPoint <= 0)
        {
            Die();
            return;
        }
    }

    private void Die()
    {
        gameObject.SetActive(false);
    }
}
