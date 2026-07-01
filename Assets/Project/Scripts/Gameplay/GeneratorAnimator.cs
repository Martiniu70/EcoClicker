using UnityEngine;

public class GeneratorAnimator : MonoBehaviour
{
    [Header("Rotação Passiva")]
    [SerializeField] private float baseRotationSpeed = 30f;
    [SerializeField] private float maxRotationSpeed  = 300f;
    [SerializeField] private float windRotationSpeed = 600f;

    private float currentRotationSpeed;
    private bool  windActive = false;

    private void Awake()
    {
        currentRotationSpeed = baseRotationSpeed;
    }

    private void Start()
    {
        if (SensorManager.Instance != null)
            SensorManager.Instance.OnWindChanged += SetWindActive;
    }

    private void Update()
    {
        float targetSpeed = windActive
            ? windRotationSpeed
            : Mathf.Lerp(baseRotationSpeed, maxRotationSpeed,
                (float)(EnergyManager.Instance != null
                    ? Mathf.Clamp01((float)EnergyManager.Instance.wattsPerSecond / 10000f)
                    : 0f));

        currentRotationSpeed = Mathf.Lerp(currentRotationSpeed, targetSpeed, Time.deltaTime * 3f);
        transform.Rotate(Vector3.forward, -currentRotationSpeed * Time.deltaTime);
    }

    private void SetWindActive(bool active)
    {
        windActive = active;
    }

    private void OnDestroy()
    {
        if (SensorManager.Instance != null)
            SensorManager.Instance.OnWindChanged -= SetWindActive;
    }
}