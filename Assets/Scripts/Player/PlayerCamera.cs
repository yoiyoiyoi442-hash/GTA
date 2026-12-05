// Unity 2022+, C#, Third-person camera
// Attach ke GameObject "CameraRig"

using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Camera Settings")]
    public float distance = 5f;
    public float height = 2f;
    public float smoothSpeed = 10f;
    public float sensitivity = 2f;
    public float minY = -20f;
    public float maxY = 60f;

    [Header("Mobile")]
    public bool useTouchRotation = true;

    private float rotX = 0f;
    private float rotY = 20f;

    void LateUpdate()
    {
        HandleTouchInput();

        Quaternion rotation = Quaternion.Euler(rotY, rotX, 0);
        Vector3 offset = rotation * new Vector3(0, height, -distance);
        Vector3 targetPos = player.position + offset;

        transform.position = Vector3.Lerp(
            transform.position, targetPos, smoothSpeed * Time.deltaTime);
        transform.LookAt(player.position + Vector3.up * 1.5f);

        player.GetComponent<PlayerController>()
            .transform.forward = new Vector3(
                Camera.main.transform.forward.x, 0,
                Camera.main.transform.forward.z).normalized;
    }

    void HandleTouchInput()
    {
        if (!useTouchRotation) return;

        foreach (Touch t in Input.touches)
        {
            if (t.position.x > Screen.width * 0.5f)
            {
                rotX += t.deltaPosition.x * sensitivity * Time.deltaTime;
                rotY -= t.deltaPosition.y * sensitivity * Time.deltaTime;
                rotY = Mathf.Clamp(rotY, minY, maxY);
            }
        }
    }
}
