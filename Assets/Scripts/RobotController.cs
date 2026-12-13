using UnityEngine;

public class RobotController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private WheelAnimator wheelAnimator;

    [Header("Movement")]
    [SerializeField] private float maxForwardSpeed = 6f;
    [SerializeField] private float maxReverseSpeed = 3f;
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float turnSpeedDeg = 110f;

    [Header("Handling")]
    [SerializeField] private float sideFriction = 14f;

    [Header("Kick (Space)")]
    [SerializeField] private Collider kickZone;
    [SerializeField] private float kickForce = 6.5f;
    [SerializeField] private float kickUpward = 0.25f;
    [SerializeField] private float kickCooldown = 0.20f;
    [SerializeField] private float kickBuffer = 0.10f;
    [SerializeField] private string ballTag = "Ball";

    private float kickBufferedUntil = -999f;
    private float lastKickTime = -999f;

    private void Reset() { if (!rb) TryGetComponent(out rb); }

    private void Awake()
    {
        if (!rb && !TryGetComponent(out rb))
            Debug.LogError("RobotController: Missing Rigidbody.");
    }

    // Buffer kick input in Update
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            kickBufferedUntil = Time.time + kickBuffer;
    }

    // Physics movement & consume kick buffer
    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        float move = Input.GetAxisRaw("Vertical");
        float turn = Input.GetAxisRaw("Horizontal");

        float targetSpeed = 0f;
        if (move > 0f) targetSpeed = move * maxForwardSpeed;
        else if (move < 0f) targetSpeed = move * maxReverseSpeed;

        Vector3 v = rb.linearVelocity;
        Vector3 up = Vector3.up, fwd = transform.forward, right = transform.right;
        Vector3 vHoriz = Vector3.ProjectOnPlane(v, up);
        float vForward = Vector3.Dot(vHoriz, fwd);
        float vSide = Vector3.Dot(vHoriz, right);

        float newVForward = Mathf.MoveTowards(vForward, targetSpeed, acceleration * dt);

        float sideKeep = Mathf.Exp(-sideFriction * dt);
        float newVSide = vSide * sideKeep;

        Vector3 newHoriz = fwd * newVForward + right * newVSide;
        Vector3 newVel = newHoriz + Vector3.Project(v, up);
        rb.linearVelocity = newVel;

        float turnDir = (move < 0f) ? -turn : turn;
        if (Mathf.Abs(turn) > 0.01f)
        {
            float yawDeg = turnDir * turnSpeedDeg * dt;
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, yawDeg, 0f));
        }

        if (wheelAnimator)
        {
            float yawRateRad = turnDir * turnSpeedDeg * Mathf.Deg2Rad;
            wheelAnimator.SetKinematics(newVForward, yawRateRad);
        }

        if (Time.time <= kickBufferedUntil
            && (Time.time - lastKickTime) >= kickCooldown)
        {
            if (TryKickBall())
            {
                lastKickTime = Time.time;
            }
            kickBufferedUntil = -999f;
        }
    }

    // Query colliders inside kick zone
    private bool TryKickBall()
    {
        if (!kickZone) return false;

        if (kickZone is BoxCollider box)
        {
            Vector3 center = box.transform.TransformPoint(box.center);
            Vector3 half = Vector3.Scale(box.size, box.transform.lossyScale) * 0.5f;
            Collider[] hits = Physics.OverlapBox(center, half, box.transform.rotation);
            return KickFirstBall(hits);
        }
        else if (kickZone is SphereCollider sphere)
        {
            Vector3 center = sphere.transform.TransformPoint(sphere.center);
            float radius = sphere.radius * Mathf.Max(
                                Mathf.Abs(sphere.transform.lossyScale.x),
                                Mathf.Abs(sphere.transform.lossyScale.y),
                                Mathf.Abs(sphere.transform.lossyScale.z));
            Collider[] hits = Physics.OverlapSphere(center, radius);
            return KickFirstBall(hits);
        }
        else
        {
            Debug.LogWarning("KickZone requires a BoxCollider or SphereCollider, with Is Trigger checked.");
            return false;
        }
    }

    // Apply velocity change only if the ball is in front
    private bool KickFirstBall(Collider[] hits)
    {
        foreach (var c in hits)
        {
            if (!c) continue;

            bool isBall = c.CompareTag(ballTag) ||
                          (c.attachedRigidbody && c.attachedRigidbody.CompareTag(ballTag));
            if (!isBall) continue;

            Rigidbody br = c.attachedRigidbody;
            if (!br) continue;

            Vector3 toBall = (br.worldCenterOfMass - (rb ? rb.worldCenterOfMass : transform.position));
            toBall.y = 0f;
            if (Vector3.Dot(transform.forward, toBall) <= 0f) continue;

            Vector3 dir = (transform.forward + Vector3.up * Mathf.Clamp01(kickUpward)).normalized;

            br.AddForce(dir * kickForce, ForceMode.VelocityChange);
            return true;
        }
        return false;
    }
}
