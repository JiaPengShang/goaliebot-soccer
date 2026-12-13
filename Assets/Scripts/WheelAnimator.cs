using UnityEngine;

[DisallowMultipleComponent]
public class WheelAnimator : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform vehicleForwardRef;
    [SerializeField] private Transform leftWheel;
    [SerializeField] private Transform rightWheel;

    [Header("Wheel Settings")]
    [SerializeField] private float wheelRadius = 0.20f;
    [Tooltip("Local spin axis; e.g. (1,0,0) = local X")]
    [SerializeField] private Vector3 spinAxisLocal = new Vector3(1, 0, 0);
    [SerializeField] private bool invertLeft = false;
    [SerializeField] private bool invertRight = false;

    [Header("Track Width")]
    [Tooltip("halfTrack = lateral distance from body center to each wheel (m). <=0 auto-estimate")]
    [SerializeField] private float halfTrack = 0f;

    private bool hasExternal;
    private float extForwardSpeed;
    private float extYawRateRad;

    public void SetKinematics(float forwardSpeed, float yawRateRad)
    {
        extForwardSpeed = forwardSpeed;
        extYawRateRad = yawRateRad;
        hasExternal = true;
    }

    private Transform forwardRef;
    private float lastYawDeg;
    private bool yawInit;

    private void Reset() { if (!rb) TryGetComponent(out rb); }

    private void Awake()
    {
        forwardRef = vehicleForwardRef ? vehicleForwardRef : (rb ? rb.transform : transform);
        if (!rb) Debug.LogWarning($"{name}: WheelAnimator missing Rigidbody reference.");

        if (halfTrack <= 0.0001f && leftWheel && rightWheel)
        {
            Vector3 lLocal = transform.InverseTransformPoint(leftWheel.position);
            Vector3 rLocal = transform.InverseTransformPoint(rightWheel.position);
            halfTrack = (Mathf.Abs(lLocal.x) + Mathf.Abs(rLocal.x)) * 0.5f;
        }
    }

    // Spin wheels based on forward speed and yaw rate
    private void LateUpdate()
    {
        if (!rb || !leftWheel || !rightWheel || wheelRadius <= 0f) return;

        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        float vForward;
        if (hasExternal) vForward = extForwardSpeed;
        else
        {
            Vector3 v = rb.linearVelocity;
            Vector3 vHoriz = Vector3.ProjectOnPlane(v, Vector3.up);
            vForward = Vector3.Dot(vHoriz, forwardRef.forward);
        }

        float yawRate;
        if (hasExternal)
        {
            yawRate = extYawRateRad;
        }
        else
        {
            float currYawDeg = transform.eulerAngles.y;
            if (!yawInit) { lastYawDeg = currYawDeg; yawInit = true; }
            float deltaYawDeg = Mathf.DeltaAngle(lastYawDeg, currYawDeg);
            yawRate = (deltaYawDeg * Mathf.Deg2Rad) / dt;
            lastYawDeg = currYawDeg;
        }

        hasExternal = false;

        float vLeft = vForward - yawRate * halfTrack;
        float vRight = vForward + yawRate * halfTrack;

        float deltaDegL = (vLeft / wheelRadius) * Mathf.Rad2Deg * dt;
        float deltaDegR = (vRight / wheelRadius) * Mathf.Rad2Deg * dt;
        if (invertLeft) deltaDegL = -deltaDegL;
        if (invertRight) deltaDegR = -deltaDegR;

        Quaternion dRotL = Quaternion.AngleAxis(deltaDegL, spinAxisLocal.normalized);
        Quaternion dRotR = Quaternion.AngleAxis(deltaDegR, spinAxisLocal.normalized);

        leftWheel.localRotation = dRotL * leftWheel.localRotation;
        rightWheel.localRotation = dRotR * rightWheel.localRotation;
    }
}
