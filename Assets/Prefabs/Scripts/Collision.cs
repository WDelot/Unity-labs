using UnityEngine;

public class Collision : MonoBehaviour
{
    private bool isDeliveryItemCollected = false;
    private Movement movementScript;

    private void Start()
    {
        // Отримуємо посилання на компонент Movement для активації бусту
        movementScript = GetComponent<Movement>();
    }

    // Відслідковування фізичних зіткнень (тверді перешкоди)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Зіткнення з перешкодою: " + collision.gameObject.name);
    }

    // Відслідковування тригерів (підбір предметів та зони)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Заїхав у тригер: " + collision.gameObject.name);

        // 1. Підбір вантажу
        if (collision.CompareTag("DeliveryItem") && !isDeliveryItemCollected)
        {
            Debug.Log("Предмет підібрано!");
            isDeliveryItemCollected = true;
            Destroy(collision.gameObject);
        }

        // 2. Доставка вантажу в точку призначення
        if (collision.CompareTag("DeliveryZone") && isDeliveryItemCollected)
        {
            Debug.Log("Item delivered");
            isDeliveryItemCollected = false; // Дозволяє підбирати новий предмет
        }

        // 3. Індивідуальне завдання: підбір прискорювача
        if (collision.CompareTag("SpeedBoost"))
        {
            if (movementScript != null)
            {
                movementScript.ApplySpeedBoost();
            }
            Destroy(collision.gameObject);
        }
    }
}