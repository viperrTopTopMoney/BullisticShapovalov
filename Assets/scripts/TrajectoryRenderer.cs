using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TrajectoryRenderer : MonoBehaviour
{
    [Header("Отрисовка")]
    [SerializeField] private int _pointsCount = 30;
    [SerializeField] private float _timeStep = 0.1f;
    [SerializeField] private float _widthLine = 0.02f;

    [Header("Физика воздуха")]
    [SerializeField] private float _mass = 1f;             
    [SerializeField] private float _radius = 0.1f;         
    [SerializeField] private float _dragCoefficient = 0.47f;
    [SerializeField] private float _airDensity = 1.225f;   
    [SerializeField] private Vector3 _wind = Vector3.zero; 

    private LineRenderer _line;
    private float _area;

    public float Mass => _mass;
    public float Radius => _radius;
    public float DragCoefficient => _dragCoefficient;
    public float AirDensity => _airDensity;
    public Vector3 Wind => _wind;

    private void Awake()
    {
        _line = GetComponent<LineRenderer>();
        _line.useWorldSpace = true;
        _line.startWidth = _widthLine;
        _line.endWidth = _widthLine;
        _line.material = new Material(Shader.Find("Sprites/Default"));

        _area = Mathf.PI * _radius * _radius;
    }

    public void DrawWithAirEuler(Vector3 startPosition, Vector3 startVelocity)
{
    Vector3 p = startPosition;
    Vector3 v = startVelocity;

    _line.positionCount = _pointsCount;

    for (int i = 0; i < _pointsCount; i++)
    {
        if (!IsVec3Finite(p) || !IsVec3Finite(v))
        {
            Debug.LogWarning($"Невалидный вектор позиции или скорости на шаге {i}: {p}, {v}");
            return; // Прекращаем рисование
        }

        _line.SetPosition(i, p);

        Vector3 vRel = v - _wind;
        float speed = vRel.magnitude;
        Vector3 drag = speed > 1e-6f ? (-0.5f * _airDensity * _dragCoefficient * _area * speed) * vRel : Vector3.zero;
        Vector3 a = Physics.gravity + drag / _mass;

        v += a * _timeStep;
        p += v * _timeStep;
    }
}

private bool IsVec3Finite(Vector3 vector)
{
    return float.IsFinite(vector.x) && float.IsFinite(vector.y) && float.IsFinite(vector.z);
}


  

public void SetParams(float mass, float radius)
{
    _mass = mass;
    _radius = radius;
    _area = Mathf.PI * _radius * _radius;
}

}
