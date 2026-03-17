using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] private float healthPoint = 30;
    Rigidbody enemyRigidbody;

    private void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody>();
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

        StartCoroutine(GetNuckback(pushDirection, nuckbackForce));
    }

    IEnumerator GetNuckback(Vector3 pushDirecition, float nuckbackForce)
    {
        enemyRigidbody.AddForce(pushDirecition * nuckbackForce, ForceMode.Impulse);
        yield return new WaitForSeconds(0.1f);
        enemyRigidbody.linearVelocity = Vector3.zero;
    }

    private void Die()
    {
        gameObject.SetActive(false);
    }
}
