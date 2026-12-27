using UnityEngine;

public class SubtleCameraMotion : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.012f;
    [SerializeField] private float frequency = 1.7f;
    private Vector3 startPosition;

    private void Awake() => startPosition = transform.localPosition;

    private void LateUpdate()
    {
        float t = Time.time * frequency;
        Vector3 offset = new Vector3(Mathf.Sin(t) * amplitude, Mathf.Sin(t * 2f) * amplitude * 0.65f, 0f);
        transform.localPosition = startPosition + offset;
    }
}