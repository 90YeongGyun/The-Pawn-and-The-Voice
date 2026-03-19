using UnityEngine;

/// <summary>
/// Kinematic 객체 간 충돌 감지 및 밀어내기 처리
/// OverlapCapsule을 사용하여 겹침을 감지하고 서로 밀어냄
/// </summary>
public class CollisionProxy : MonoBehaviour
{
    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;
    private float separationForce = 5f; // 밀어내는 강도

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();
    }

    private void FixedUpdate()
    {
        if (rb == null || capsuleCollider == null || !rb.isKinematic)
            return;

        HandleCollisions();
    }

    private void HandleCollisions()
    {
        // 현재 캡슐 콜라이더의 월드 좌표와 회전에서 두 구의 위치 계산
        Vector3 capsuleTop = rb.position + rb.rotation * capsuleCollider.center + Vector3.up * (capsuleCollider.height / 2 - capsuleCollider.radius);
        Vector3 capsuleBottom = rb.position + rb.rotation * capsuleCollider.center - Vector3.up * (capsuleCollider.height / 2 - capsuleCollider.radius);
        float radius = capsuleCollider.radius;

        // OverlapCapsule로 겹친 콜라이더 감지
        Collider[] overlaps = Physics.OverlapCapsule(capsuleTop, capsuleBottom, radius);

        foreach (Collider other in overlaps)
        {
            if (other.gameObject == gameObject)
                continue;

            Rigidbody otherRb = other.GetComponent<Rigidbody>();
            if (otherRb == null || !otherRb.isKinematic)
                continue;

            // 겹친 객체들을 서로 밀어냄
            SeparateFromCollider(other, otherRb);
        }
    }

    private void SeparateFromCollider(Collider other, Rigidbody otherRb)
    {
        Vector3 directionAwayFromOther = (rb.position - otherRb.position).normalized;
        if (directionAwayFromOther.sqrMagnitude < 0.001f)
            directionAwayFromOther = Vector3.forward;

        // 나는 내 방향으로, 상대는 상대 방향으로 밀어냄
        float pushDistance = 0.01f; // 매 프레임 조금씩 밀어냄
        rb.MovePosition(rb.position + directionAwayFromOther * pushDistance);
        otherRb.MovePosition(otherRb.position - directionAwayFromOther * pushDistance);
    }
}
