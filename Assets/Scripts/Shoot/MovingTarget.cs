using UnityEngine;

public class MovingTarget : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private Vector3 moveDirection = Vector3.right; // Hara getsin? (Sağa-sola)
    [SerializeField] private float speed = 3f;
    [SerializeField] private float range = 5f; // Nə qədər məsafəyə gedib qayıtsın

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // PingPong funksiyası ilə yumşaq gedib-gəlmə (Sine wave)
        float offset = Mathf.Sin(Time.time * speed) * range;
        transform.position = startPos + (moveDirection * offset);
    }
}