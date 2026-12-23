using UnityEngine;
using UnityEngine.InputSystem;

// Лаби 3-5: керування лижником, оберти, предмети, дані зі Scriptable Objects
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private SkierData skierData;

    [Header("Scene")]
    [SerializeField] private SurfaceEffector2D ground;
    [SerializeField] private Animator animator;

    [Header("Defaults (використовуються, якщо SkierData не призначено)")]
    [SerializeField] private float torque = 8f;
    [SerializeField] private float minSpeed = 6f;
    [SerializeField] private float maxSpeed = 22f;
    [SerializeField] private float speedChange = 8f;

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

        // Базові характеристики з Scriptable Object
        float startSpeed = ground.speed;
        if (skierData != null)
        {
            startSpeed = skierData.startSpeed;
            torque = skierData.torque;
            minSpeed = skierData.minSpeed;
            maxSpeed = skierData.maxSpeed;
            speedChange = skierData.speedChange;
        }

        // Пасивна прокачка: бонуси зі збережень
        torque += UpgradeLibrary.Bonus(UpgradeType.Torque);
        maxSpeed += UpgradeLibrary.Bonus(UpgradeType.MaxSpeed);
        startSpeed = PlayerPrefs.GetFloat("Speed", startSpeed) + UpgradeLibrary.Bonus(UpgradeType.StartSpeed);
        ground.speed = Mathf.Clamp(startSpeed, minSpeed, maxSpeed);

        CreateMagnet(UpgradeLibrary.Bonus(UpgradeType.PickupRadius));
    }

    // Додатковий тригер навколо гравця збільшує радіус підбору
    private void CreateMagnet(float bonus)
    {
        if (bonus <= 0f) return;
        var magnet = new GameObject("Magnet");
        magnet.transform.SetParent(transform, false);
        var circle = magnet.AddComponent<CircleCollider2D>();
        circle.isTrigger = true;
        circle.radius = 1f + bonus;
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
        if (!other.enabled) return;

        if (other.CompareTag("Collectible"))
        {
            other.enabled = false;
            Destroy(other.gameObject);
            collected++;
            SaveSystem.AddCoins(1);
            Debug.Log("Зібрано предметів: " + collected);
        }
        else if (other.CompareTag("Finish") && !finished)
        {
            finished = true;
            if (flips > SaveSystem.Data.bestFlips) SaveSystem.Data.bestFlips = flips;
            SaveSystem.Save();
            Debug.Log($"ФІНІШ! Обертів: {flips}, зібрано предметів: {collected}");
        }
    }
}
