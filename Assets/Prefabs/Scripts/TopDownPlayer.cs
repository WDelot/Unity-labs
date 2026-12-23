using UnityEngine;
using UnityEngine.InputSystem;

// Керування гравцем у підземеллі (вид зверху, WASD / стрілки)
[RequireComponent(typeof(Rigidbody2D))]
public class TopDownPlayer : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private InputAction moveAction;
    private Rigidbody2D rb;
    private Vector2 input;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
    }

    private void Update()
    {
        input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = input * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.enabled || !other.CompareTag("Collectible")) return;

        other.enabled = false;
        Destroy(other.gameObject);
        DungeonGenerator.Instance.CoinCollected();
    }
}
