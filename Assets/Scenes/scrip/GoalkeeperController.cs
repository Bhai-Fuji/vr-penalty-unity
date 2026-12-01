using UnityEngine;

public class GoalkeeperController : MonoBehaviour
{
    [Header("Movement")]
    public Transform leftPoint;
    public Transform rightPoint;
    public float speed = 3f;

    [Header("Dive Settings")]
    public float diveDelay = 0.5f;     // Задержка перед прыжком
    public float diveDuration = 0.3f;  // Длительность прыжка

    private Transform targetPoint;
    private Vector3 originalScale;
    private bool isDiving = false;

    void Start()
    {
        if (leftPoint == null || rightPoint == null)
        {
            Debug.LogError("Вратарю не назначены точки патруля!");
            return;
        }

        // Начинаем с левой точки
        targetPoint = leftPoint;
        transform.position = targetPoint.position;
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (isDiving) return; // Во время прыжка не двигаемся

        // Движение к цели
        Vector3 direction = (targetPoint.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;

        // Если дошли до точки, меняем цель
        if (Vector3.Distance(transform.position, targetPoint.position) < 0.1f)
        {
            SwitchTarget();
        }
    }

    void SwitchTarget()
    {
        // Переключаемся между левой и правой точкой
        targetPoint = (targetPoint == leftPoint) ? rightPoint : leftPoint;
    }

    // Метод для прыжка вратаря (вызывается при ударе)
    public void Dive(Vector3 ballDirection)
    {
        if (isDiving) return;

        StartCoroutine(DiveRoutine(ballDirection));
    }

    System.Collections.IEnumerator DiveRoutine(Vector3 ballDirection)
    {
        isDiving = true;

        // Небольшая задержка перед прыжком (реализм)
        yield return new WaitForSeconds(diveDelay);

        // Направление прыжка: в сторону мяча
        Vector3 diveDirection = ballDirection;
        diveDirection.y = 0;
        diveDirection.Normalize();

        // Сплющиваем вратаря при прыжке
        transform.localScale = new Vector3(originalScale.x * 1.2f, originalScale.y * 0.5f, originalScale.z);

        float elapsed = 0;
        Vector3 startPos = transform.position;
        Vector3 endPos = transform.position + diveDirection * 1.5f;

        while (elapsed < diveDuration)
        {
            float t = elapsed / diveDuration;
            transform.position = Vector3.Lerp(startPos, endPos, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Возвращаемся в исходную точку
        elapsed = 0;
        while (elapsed < diveDuration)
        {
            float t = elapsed / diveDuration;
            transform.position = Vector3.Lerp(endPos, startPos, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Восстанавливаем форму
        transform.localScale = originalScale;
        isDiving = false;
    }

    void OnTriggerEnter(Collider other)
    {
        // Если мяч коснулся вратаря
        if (other.CompareTag("SoccerBall"))
        {
            Debug.Log("Вратарь поймал мяч!");
            Destroy(other.gameObject);
        }
    }
}