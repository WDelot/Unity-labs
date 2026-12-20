using UnityEngine;
using UnityEngine.InputSystem;

// Лаба 3: обертання лижника, зміна швидкості, підрахунок обертів і предметів
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private SurfaceEffector2D ground;
    [SerializeField] private float torque = 8f;
    [SerializeField] private float minSpeed = 6f;
    [SerializeField] private float maxSpeed = 22f;
    [SerializeField] private float speedChange = 8f;

    [SerializeField] private Animator animator;

    public int Flips => flips;
    public int Collected => collected;
    public bool Finished => finished;

    private InputAction moveAction;
    private Rigidbody2D rb;
    private Vector2 startPosition;
    private float lastAngle;
    private float angleSum;
    private int flips;
    private int collected;
    private bool finished;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
        startPosition = rb.position;
        lastAngle = rb.rotation;
        // Початкова швидкість із меню налаштувань
        ground.speed = PlayerPrefs.GetFloat("Speed", ground.speed);
    }

    private void Update()
    {
        // Стрілки вгору/вниз (W/S) змінюють швидкість
        float y = moveAction.ReadValue<Vector2>().y;
        ground.speed = Mathf.Clamp(ground.speed + y * speedChange * Time.deltaTime, minSpeed, maxSpeed);

        // Якщо гравець випав за карту, повертаємо на старт
        if (rb.position.y < -40f)
        {
            rb.position = startPosition;
            rb.rotation = 0f;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            lastAngle = 0f;
            angleSum = 0f;
        }
    }

    private void FixedUpdate()
    {
        // Стрілки вліво/вправо (A/D) обертають персонажа
        float x = moveAction.ReadValue<Vector2>().x;
        if (x < 0f) rb.AddTorque(torque);
        else if (x > 0f) rb.AddTorque(-torque);

        // Зміна анімації під час обертання
        if (animator != null) animator.SetBool("IsSpinning", x != 0f);

        CountFlips();
    }

    private void CountFlips()
    {
        angleSum += Mathf.DeltaAngle(lastAngle, rb.rotation);
        lastAngle = rb.rotation;

        if (Mathf.Abs(angleSum) >= 360f)
        {
            flips++;
            angleSum -= Mathf.Sign(angleSum) * 360f;
            Debug.Log("Оберт! Всього: " + flips);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Collectible"))
        {
            other.enabled = false;
            Destroy(other.gameObject);
            collected++;
            Debug.Log("Зібрано предметів: " + collected);
        }
        else if (other.CompareTag("Finish") && !finished)
        {
            finished = true;
            Debug.Log($"ФІНІШ! Обертів: {flips}, зібрано предметів: {collected}");
        }
    }
}
