using UnityEngine;

public class KickZoneKicker : MonoBehaviour
{
    [Header("Kick Settings")]
    [SerializeField] private string ballTag = "Ball";
    [SerializeField] private float impulse = 8f;
    [SerializeField] private float upward = 0.2f;
    [SerializeField] private float cooldown = 0.25f;

    private float lastKickTime = -999f;

    // Kick when Space or Mouse0 is pressed while the ball stays inside the trigger
    private void OnTriggerStay(Collider other)
    {
        if (Time.time - lastKickTime < cooldown) return;

        bool pressed = Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);
        if (!pressed) return;

        if (!(other.CompareTag(ballTag) ||
              (other.attachedRigidbody && other.attachedRigidbody.CompareTag(ballTag))))
            return;

        Rigidbody ballRb = other.attachedRigidbody;
        if (!ballRb)
        {
            ballRb = other.GetComponentInParent<Rigidbody>();
            if (!ballRb) return;
        }

        Vector3 fwd = transform.parent ? transform.parent.forward : transform.forward;
        Vector3 dir = (fwd + Vector3.up * upward).normalized;

        ballRb.AddForce(dir * impulse, ForceMode.Impulse);
        lastKickTime = Time.time;
    }

#if UNITY_EDITOR
    // Visualize trigger bounds in the Scene view
    private void OnDrawGizmosSelected()
    {
        var col = GetComponent<Collider>();
        if (!col) return;
        Gizmos.color = Color.yellow;
        Gizmos.matrix = transform.localToWorldMatrix;
        if (col is BoxCollider b)
        {
            Gizmos.DrawWireCube(b.center, b.size);
        }
    }
#endif
}
