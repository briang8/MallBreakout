using UnityEngine;

// Gentle up-and-down float for pickups so they stand out from the floor clutter.
public class FloatBob : MonoBehaviour
{
    [SerializeField] private float height = 0.12f;
    [SerializeField] private float speed = 2.5f;

    private Vector3 _start;
    private float _phase;

    private void Start()
    {
        _start = transform.position;
        _phase = Random.value * Mathf.PI * 2f; // so several pickups don't bob in sync
    }

    private void Update()
    {
        transform.position = _start + Vector3.up * (Mathf.Sin(Time.time * speed + _phase) * height);
    }
}
