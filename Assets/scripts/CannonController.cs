using UnityEngine;
using UnityEngine.InputSystem;

public class CannonController : MonoBehaviour
{
    public Transform cannonRoot;          
    public Transform launchPoint;       
    public TrajectoryRenderer trajectoryRenderer;
    [SerializeField] private GameObject projectilePrefab;

    public float moveSpeed = 5f;
    public float rotateSpeed = 90f;
    public float launchSpeed = 20f;
    public float massMin = 0.5f, massMax = 2f;
    public float radiusMin = 0.05f, radiusMax = 0.25f;

    private float currentMass;
    private float currentRadius;

    private void Start()
    {
        GenerateRandomParams();
        UpdatePreview();
    }

    private void Update()
    {
        HandleShootInput();
    }







    private void HandleShootInput()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Fire();
            GenerateRandomParams();
            UpdatePreview();
        }
    }

    private void GenerateRandomParams()
    {
        currentMass = Random.Range(massMin, massMax);
        currentRadius = Random.Range(radiusMin, radiusMax);
        if (trajectoryRenderer != null)
            trajectoryRenderer.SetParams(currentMass, currentRadius);
    }

    private void UpdatePreview()
    {
        if (trajectoryRenderer == null || launchPoint == null) return;
        Vector3 startPos = launchPoint.position;
        Vector3 initialVelocity = launchPoint.forward * launchSpeed;
        trajectoryRenderer.DrawWithAirEuler(startPos, initialVelocity);
    }

    private void Fire()
{
    if (projectilePrefab == null || launchPoint == null) return;

    GameObject proj = Instantiate(projectilePrefab, launchPoint.position, Quaternion.identity);
    float diameter = currentRadius * 2f;
    proj.transform.localScale = Vector3.one * diameter;

    Rigidbody rb = proj.GetComponent<Rigidbody>();
    if (rb != null)
    {
        rb.mass = currentMass;
        rb.linearVelocity = launchPoint.forward * launchSpeed;  // исправлено
    }

    QuadraticDrag qd = proj.GetComponent<QuadraticDrag>();
    if (qd != null && trajectoryRenderer != null)
    {
        qd.SetPhysicalParams(
            currentMass, currentRadius,
            trajectoryRenderer.DragCoefficient,
            trajectoryRenderer.AirDensity,
            trajectoryRenderer.Wind,
            launchPoint.forward * launchSpeed
        );
    }
    proj.tag = "Projectile";
}

}
