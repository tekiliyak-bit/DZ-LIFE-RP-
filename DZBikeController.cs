using UnityEngine;

// First playable motorcycle controller for DZ LIFE RP.
// Attach to a motorcycle root object that has a Rigidbody and a Collider.
[RequireComponent(typeof(Rigidbody))]
public class DZBikeController : MonoBehaviour
{
    [Header("Driving")]
    public float acceleration = 18f;
    public float maxSpeed = 28f;
    public float reverseSpeed = 7f;
    public float steeringSpeed = 85f;
    public float brakeStrength = 24f;
    public float leanAngle = 18f;

    [Header("References")]
    public Transform visualBody;

    Rigidbody rb;
    float throttle;
    float steering;
    bool braking;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 180f;
        rb.drag = 0.35f;
        rb.angularDrag = 2.5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    // Mobile UI or other scripts can call this.
    public void SetInput(float throttleValue, float steeringValue, bool brakeValue)
    {
        throttle = Mathf.Clamp(throttleValue, -1f, 1f);
        steering = Mathf.Clamp(steeringValue, -1f, 1f);
        braking = brakeValue;
    }

    void Update()
    {
        // Keyboard fallback for testing in Unity Editor.
        if (Application.isEditor)
        {
            throttle = Input.GetAxisRaw("Vertical");
            steering = Input.GetAxisRaw("Horizontal");
            braking = Input.GetKey(KeyCode.Space);
        }
    }

    void FixedUpdate()
    {
        Vector3 flatVelocity = Vector3.ProjectOnPlane(rb.velocity, Vector3.up);
        float forwardSpeed = Vector3.Dot(flatVelocity, transform.forward);

        if (throttle > 0f && forwardSpeed < maxSpeed)
            rb.AddForce(transform.forward * throttle * acceleration, ForceMode.Acceleration);
        else if (throttle < 0f && forwardSpeed > -reverseSpeed)
            rb.AddForce(transform.forward * throttle * acceleration * 0.55f, ForceMode.Acceleration);

        if (braking)
            rb.AddForce(-flatVelocity.normalized * brakeStrength, ForceMode.Acceleration);

        float speedFactor = Mathf.Clamp01(flatVelocity.magnitude / 4f);
        if (flatVelocity.sqrMagnitude > 0.15f)
        {
            float direction = forwardSpeed >= 0f ? 1f : -1f;
            float turn = steering * steeringSpeed * speedFactor * direction * Time.fixedDeltaTime;
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turn, 0f));
        }

        if (visualBody != null)
        {
            float targetLean = -steering * leanAngle * speedFactor;
            Quaternion target = Quaternion.Euler(0f, visualBody.localEulerAngles.y, targetLean);
            visualBody.localRotation = Quaternion.Slerp(
                visualBody.localRotation, target, 7f * Time.fixedDeltaTime);
        }
    }
}
