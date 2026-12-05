// Unity 2022+, C#, Vehicle SA-style
// Attach ke root GameObject kendaraan

using UnityEngine;

public class VehicleController : MonoBehaviour
{
    [Header("Wheels")]
    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;

    public Transform frontLeftTransform;
    public Transform frontRightTransform;
    public Transform rearLeftTransform;
    public Transform rearRightTransform;

    [Header("Stats")]
    public float motorForce = 1500f;
    public float brakeForce = 3000f;
    public float maxSteerAngle = 35f;
    public float maxSpeed = 120f;

    [Header("Mobile Input")]
    public Joystick driveJoystick;

    private float currentSpeed;
    private Rigidbody rb;
    public bool isOccupied = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0, -0.5f, 0);
    }

    void FixedUpdate()
    {
        if (!isOccupied) return;
        currentSpeed = rb.velocity.magnitude * 3.6f;
        float accel = driveJoystick.Vertical;
        float steer = driveJoystick.Horizontal;
        Drive(accel, steer);
        UpdateWheelMeshes();
    }

    void Drive(float accel, float steer)
    {
        float steerAngle = steer * maxSteerAngle;
        frontLeftWheel.steerAngle = steerAngle;
        frontRightWheel.steerAngle = steerAngle;

        if (currentSpeed < maxSpeed)
        {
            frontLeftWheel.motorTorque = accel * motorForce;
            frontRightWheel.motorTorque = accel * motorForce;
        }
        else
        {
            frontLeftWheel.motorTorque = 0;
            frontRightWheel.motorTorque = 0;
        }

        float brake = (Mathf.Abs(accel) < 0.1f) ? brakeForce * 0.3f : 0f;
        rearLeftWheel.brakeTorque = brake;
        rearRightWheel.brakeTorque = brake;
    }

    void UpdateWheelMeshes()
    {
        UpdateWheel(frontLeftWheel, frontLeftTransform);
        UpdateWheel(frontRightWheel, frontRightTransform);
        UpdateWheel(rearLeftWheel, rearLeftTransform);
        UpdateWheel(rearRightWheel, rearRightTransform);
    }

    void UpdateWheel(WheelCollider col, Transform mesh)
    {
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }

    public void SetOccupied(bool state)
    {
        isOccupied = state;
    }
}
