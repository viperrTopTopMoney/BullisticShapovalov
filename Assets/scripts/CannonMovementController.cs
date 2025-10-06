using UnityEngine;
using UnityEngine.InputSystem;

public class CannonMovementController : MonoBehaviour
{
    [Header("References")]
    public Transform cannonRoot;                 // назначить CannonRoot
    public Transform launchPoint;                // назначить LaunchPoint (дочерний CannonRoot)
    public TrajectoryRenderer trajectoryRenderer; // назначить компонент дуги (дочерний CannonRoot)

    [Header("Motion")]
    public float moveSpeed = 5f;
    public float rotateSpeed = 90f;

    [Header("Shot (for preview)")]
    public float launchSpeed = 20f;              // скорость для расчёта дуги

    private void Update()
    {
        HandleMovementInput();
    }

    private void HandleMovementInput()
    {
        if (Keyboard.current == null || cannonRoot == null) return;

        float forward = 0f;
        float right = 0f;

        if (Keyboard.current.wKey.isPressed) forward += 1f;
        if (Keyboard.current.sKey.isPressed) forward -= 1f;
        if (Keyboard.current.aKey.isPressed) right -= 1f;
        if (Keyboard.current.dKey.isPressed) right += 1f;

        Vector3 localMove = new Vector3(right, 0f, forward);

        if (localMove.sqrMagnitude > 0.001f)
        {
            localMove.Normalize();
            Vector3 worldMove = cannonRoot.TransformDirection(localMove);

            Vector3 newPos = cannonRoot.position + worldMove * moveSpeed * Time.deltaTime;
            newPos.y = cannonRoot.position.y; // фикс высоты
            cannonRoot.position = newPos;

            UpdateTrajectoryPreview();
        }

        bool rotated = false;
        if (Keyboard.current.qKey.isPressed)
        {
            cannonRoot.Rotate(Vector3.up, -rotateSpeed * Time.deltaTime, Space.World);
            rotated = true;
        }
        if (Keyboard.current.eKey.isPressed)
        {
            cannonRoot.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
            rotated = true;
        }
        if (rotated) UpdateTrajectoryPreview();
    }

    private void UpdateTrajectoryPreview()
{
    if (trajectoryRenderer == null || launchPoint == null) return;

    Vector3 startPos = launchPoint.position;
    Vector3 initialVel = launchPoint.forward * launchSpeed;

    if (!IsVec3Finite(startPos) || !IsVec3Finite(initialVel))
    {
        Debug.LogWarning("Дуга не будет отрисована: некорректные координаты!");
        return;
    }

    trajectoryRenderer.DrawWithAirEuler(startPos, initialVel);
}

private bool IsVec3Finite(Vector3 v)
{
    return float.IsFinite(v.x) && float.IsFinite(v.y) && float.IsFinite(v.z);
}

}
