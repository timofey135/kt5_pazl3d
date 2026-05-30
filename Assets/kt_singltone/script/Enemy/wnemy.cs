using UnityEngine;
using UnityEngine.EventSystems;

public class ClickableEnemy : MonoBehaviour, IPointerClickHandler
{
    [Header("Enemy Settings")]
    [SerializeField] private Color[] possibleColors; // Массив возможных цветов
    [SerializeField] private bool useRandomColor = true; // Использовать случайный цвет из массива
    [SerializeField] private bool useFullyRandomColor = false; // Использовать полностью случайный RGB цвет

    private Renderer objectRenderer;
    private Color currentColor;

    private void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer == null)
        {
            objectRenderer = GetComponentInChildren<Renderer>();
        }
    }

    private void Start()
    {
        // При спавне назначаем случайный цвет
        AssignRandomColor();
    }

    private void AssignRandomColor()
    {
        if (objectRenderer == null) return;

        if (useFullyRandomColor)
        {
            // Полностью случайный RGB цвет
            currentColor = new Color(
                Random.Range(0f, 1f),
                Random.Range(0f, 1f),
                Random.Range(0f, 1f)
            );
        }
        else if (useRandomColor && possibleColors != null && possibleColors.Length > 0)
        {
            // Случайный цвет из заданного массива
            int randomIndex = Random.Range(0, possibleColors.Length);
            currentColor = possibleColors[randomIndex];
        }
        else
        {
            // Цвет по умолчанию
            currentColor = Color.red;
        }

        objectRenderer.material.color = currentColor;
        Debug.Log($"Enemy spawned with color: {currentColor}");
    }

    // Обработка клика
    public void OnPointerClick(PointerEventData eventData)
    {
        // Уничтожаем объект
        Destroy(gameObject);
        Debug.Log($"Enemy with color {currentColor} destroyed!");
    }

    // Опционально: добавить эффекты при уничтожении
    private void OnDestroy()
    {
        // Можно добавить эффект взрыва, звук или частицы
        Debug.Log($"Enemy destroyed at position {transform.position}");
    }
}