using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GoalieAI : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform ball;
    private Rigidbody ballRb;

    [Header("Match Player Rules")]
    [SerializeField] private float maxForwardSpeed = 6f;
    [SerializeField] private float maxReverseSpeed = 3f;
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float turnSpeedDeg = 110f;
    [SerializeField] private float sideFriction = 14f;

    [Header("Goal Line & Range")]
    [SerializeField] private float patrolZ = 7.45f;
    [SerializeField] private float minX = -8.5f;
    [SerializeField] private float maxX = 8.5f;
    [SerializeField] private float wallClearance = 0.8f;
    [SerializeField] private float homeX = 0f;

    [Header("Interception (prediction/weights)")]
    [SerializeField] private float maxLookahead = 1.2f;
    [SerializeField] private float anticipate = 0.45f;
    [SerializeField] private float threatZBand = 4.0f;
    [SerializeField] private float farRelax = 0.35f;

    [Header("Anti-Stuck / Stability")]
    [SerializeField] private float unstickSpeed = 0.06f;
    [SerializeField] private float nudgeStrength = 1.4f;
    [SerializeField] private float repelWhenPushed = 0.6f;
    [SerializeField] private float pullBackSpeed = 3f;
    [SerializeField] private float smoothDirTime = 0.06f;

    private int goalSign;

    private Vector3 lastBallPos;
    private bool ballInit;
    private float desiredX;
    private float desiredXVelRef;

    private void Reset() { if (!rb) TryGetComponent(out rb); }

    private void Awake()
    {
        if (!rb) TryGetComponent(out rb);
        if (ball)
        {
            ballRb = ball.GetComponentInChildren<Rigidbody>();
            lastBallPos = ball.position;
            ballInit = true;
        }
        goalSign = patrolZ >= 0f ? +1 : -1;

        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    // Fallback: use position delta if ballRb missing
    private Vector3 GetBallVelocity(float dt)
    {
        if (ballRb)
        {
            return ballRb.linearVelocity;
        }
        if (!ballInit || dt <= 0f) return Vector3.zero;
        Vector3 v = (ball.position - lastBallPos) / dt;
        return v;
    }

    // Main AI physics loop
    private void FixedUpdate()
    {
        if (!rb || !ball) return;
        float dt = Time.fixedDeltaTime;

        Vector3 ballPos = ball.position;
        Vector3 ballVel = GetBallVelocity(dt);
        if (ballInit) lastBallPos = ballPos; else { lastBallPos = ballPos; ballInit = true; }

        float dzToLine = patrolZ - ballPos.z;
        float vzToGoal = goalSign * ballVel.z;
        bool ballInThreatBand = goalSign * dzToLine >= 0f && Mathf.Abs(dzToLine) <= threatZBand;
        bool incoming = vzToGoal > 0.05f || ballInThreatBand;

        float t;
        if (Mathf.Abs(vzToGoal) > 0.05f)
            t = Mathf.Clamp((goalSign * dzToLine) / Mathf.Max(vzToGoal, 0.001f), 0f, maxLookahead);
        else
            t = Mathf.Clamp(0.5f, 0f, maxLookahead);

        float predictedX = ballPos.x + ballVel.x * t;
        float targetXRaw;
        if (incoming)
        {
            targetXRaw = predictedX + ballVel.x * anticipate * 0.5f;
        }
        else
        {
            targetXRaw = Mathf.Lerp(predictedX, homeX, farRelax);
        }

        targetXRaw = Mathf.Clamp(targetXRaw, minX + wallClearance, maxX - wallClearance);

        desiredX = Mathf.SmoothDamp(desiredX == 0f ? transform.position.x : desiredX,
                                    targetXRaw, ref desiredXVelRef, smoothDirTime);

        Vector3 target = new Vector3(desiredX, transform.position.y, patrolZ);
        Vector3 to = target - transform.position; to.y = 0f;

        Vector3 fwd = transform.forward;
        Vector3 dir = to.sqrMagnitude > 1e-6f ? to.normalized : fwd;
        float signed = Vector3.SignedAngle(fwd, dir, Vector3.up);
        float step = Mathf.Clamp(signed, -turnSpeedDeg * dt, turnSpeedDeg * dt);
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, step, 0f));

        float dist = to.magnitude;
        float desire = Mathf.Clamp01(dist * 0.8f);
        float targetSpeed = desire * maxForwardSpeed;

        Vector3 v = rb.linearVelocity;
        Vector3 up = Vector3.up, right = transform.right;
        Vector3 vHoriz = Vector3.ProjectOnPlane(v, up);
        float vForward = Vector3.Dot(vHoriz, fwd);
        float vSide = Vector3.Dot(vHoriz, right);

        float newVForward = Mathf.MoveTowards(vForward, targetSpeed, acceleration * dt);

        float sideKeep = Mathf.Exp(-sideFriction * dt);
        float newVSide = vSide * sideKeep;

        Vector3 newHoriz = fwd * newVForward + right * newVSide;
        rb.linearVelocity = newHoriz + Vector3.Project(v, up);

        float x = transform.position.x;
        bool nearRight = x > maxX - wallClearance * 0.5f;
        bool nearLeft = x < minX + wallClearance * 0.5f;
        Vector3 hv = newHoriz; hv.y = 0f;

        if (hv.magnitude < unstickSpeed)
        {
            if (nearRight) rb.AddForce(-transform.right * nudgeStrength, ForceMode.VelocityChange);
            else if (nearLeft) rb.AddForce(transform.right * nudgeStrength, ForceMode.VelocityChange);
        }

        if (hv.magnitude < unstickSpeed * 0.5f && dist < 0.6f)
        {
            float minBack = -repelWhenPushed;
            newVForward = Mathf.Min(newVForward, minBack);
            rb.linearVelocity = transform.forward * newVForward + right * newVSide + Vector3.Project(v, up);
        }

        float zToLine = rb.position.z - patrolZ;
        if (goalSign * zToLine > 0f)
        {
            Vector3 p = rb.position;
            p.z = Mathf.MoveTowards(p.z, patrolZ, pullBackSpeed * dt);
            rb.MovePosition(p);
        }
    }
}
