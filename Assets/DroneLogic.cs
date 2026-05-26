using UnityEngine;

public class DroneLogic : MonoBehaviour
{
    public float speed = 5.0f;          // Скорость движения вперед
    public float rotationSpeed = 15.0f; // Скорость поворота (чтобы дрон летел по кругу)
    private bool isPatrolling = true;   // Летит ли дрон сейчас в патруле

    void Update()
    {
        // Если дрон в режиме патруля, он летит по кругу
        if (isPatrolling)
        {
            // Двигаемся вперед
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
            // Слегка поворачиваем в сторону, создавая круг
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }
    }

    // Этот метод срабатывает автоматически, когда невидимая сфера дрона касается любого объекта
    void OnTriggerEnter(Collider other)
    {
        // Проверяем, имеет ли объект, который мы задели, метку (Tag) "Fire"
        if (other.CompareTag("Fire"))
        {
            isPatrolling = false; // Останавливаем движение (дрон зависает)

            // Выводим в нижнюю консоль координаты обнаруженного пожара
            Debug.Log("ВНИМАНИЕ! Обнаружена тепловая аномалия! Координаты пожара: " + other.transform.position);
        }
    }
}

