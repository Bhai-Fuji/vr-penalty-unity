using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class VRMenuController : MonoBehaviour
{
    public GameObject menuPanel;
    public float distanceFromPlayer = 1.5f;  // Расстояние перед игроком
    public float heightOffset = 0.5f;        // Высота от центра камеры

    private bool isMenuOpen = false;
    private Transform playerHead;
    private Vector3 originalMenuScale;

    void Start()
    {
        // Находим камеру игрока
        if (Camera.main != null)
            playerHead = Camera.main.transform;

        // Сохраняем исходный масштаб меню
        if (menuPanel != null)
        {
            originalMenuScale = menuPanel.transform.localScale;
            menuPanel.SetActive(false);
        }
    }

    void Update()
    {
        // Открытие/закрытие по ESC
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ToggleMenu();
        }
    }

    public void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;

        if (isMenuOpen)
        {
            // Помещаем меню перед игроком
            PositionMenuInFrontOfPlayer();
            menuPanel.SetActive(true);

            // Останавливаем время
            Time.timeScale = 0f;

            // Показываем курсор
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            menuPanel.SetActive(false);

            // Возвращаем время
            Time.timeScale = 1f;

            // Скрываем курсор
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        Debug.Log("Меню открыто: " + isMenuOpen);
    }

    void PositionMenuInFrontOfPlayer()
    {
        if (playerHead == null || menuPanel == null) return;

        // Позиция: перед камерой
        Vector3 forward = playerHead.forward;
        forward.y = 0; // Убираем наклон вверх/вниз
        forward.Normalize();

        Vector3 newPosition = playerHead.position + forward * distanceFromPlayer;
        newPosition.y = playerHead.position.y + heightOffset;

        menuPanel.transform.position = newPosition;

        // Меню всегда смотрит на игрока (поворачиваем к камере)
        menuPanel.transform.LookAt(playerHead);

        // Корректируем поворот (чтобы текст не был перевёрнут)
        menuPanel.transform.Rotate(0, 180, 0);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Debug.Log("Выход из игры");
        Application.Quit();
    }
}