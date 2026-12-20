using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotateSpeed = 150f;

    // Поля для індивідуального завдання (прискорення)
    [SerializeField] private float boostSpeedMultiplier = 1.8f;
    [SerializeField] private float boostDuration = 3f;

    private float currentMoveSpeed;
    private float boostTimer = 0f;
    private bool isBoosted = false;

    private void Start()
    {
        currentMoveSpeed = moveSpeed;
    }

    private void Update()
    {
        // Логіка таймера прискорення (для індивідуального завдання)
        if (isBoosted)
        {
            boostTimer -= Time.deltaTime;
            if (boostTimer <= 0f)
            {
                currentMoveSpeed = moveSpeed;
                isBoosted = false;
                Debug.Log("Прискорення закінчилося");
            }
        }

        // Керування поворотом (клавіші A / D)
        float rotateDir = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey("a"))
        {
            rotateDir = 1f;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey("d"))
        {
            rotateDir = -1f;
        }

        // Керування рухом вперед/назад (клавіші W / S)
        float moveDir = 0f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey("w"))
        {
            moveDir = 1f;
        }
        else if (Input.GetKey(KeyCode.S) || Input.GetKey("s"))
        {
            moveDir = -1f;
        }

        // Застосування обертання та переміщення з урахуванням Time.deltaTime
        float rotateAmount = rotateDir * rotateSpeed * Time.deltaTime;
        float moveAmount = moveDir * currentMoveSpeed * Time.deltaTime;

        transform.Rotate(0f, 0f, rotateAmount);
        transform.Translate(0f, moveAmount, 0f);
    }

    // Публічний метод активації бусту для заклику зі скрипту колізій
    public void ApplySpeedBoost()
    {
        currentMoveSpeed = moveSpeed * boostSpeedMultiplier;
        boostTimer = boostDuration;
        isBoosted = true;
        Debug.Log("Отримано прискорення!");
    }
}