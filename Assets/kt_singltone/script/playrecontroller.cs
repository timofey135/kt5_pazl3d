using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip backgroundMusic;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;

    private Rigidbody rb;
    private bool isGrounded = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        // Воспроизводим музыку при старте через GameManager (Singleton)
        if (backgroundMusic != null && gamemanager.Instance != null)
        {
            gamemanager.Instance.AudioManager.PlayMusic(backgroundMusic, true, 0.5f);
        }
        else
        {
            Debug.LogWarning("Background music is null or GameManager not found!");
        }
    }

    // Обработчик перезагрузки уровня
    public void OnReload(InputAction.CallbackContext context)
    {
        if (context.performed && gamemanager.Instance != null)
        {
            // Воспроизводим звук перезагрузки через AudioManager
            if (deathSound != null)
            {
                gamemanager.Instance.AudioManager.PlaySFX(deathSound, 0.8f);
            }
            else
            {
                Debug.LogWarning("Death sound is null!");
            }

            // Перезагружаем сцену с сохранением данных текущего игрока
            gamemanager.Instance.ReloadSceneWithPlayerData(gameObject);
        }
    }

    // Обработчик прыжка
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded && gamemanager.Instance != null)
        {
            // Воспроизводим звук прыжка с случайной высотой тона
            if (jumpSound != null)
            {
                gamemanager.Instance.AudioManager.PlaySFX(jumpSound, 0.5f, Random.Range(0.9f, 1.1f));
            }
            else
            {
                Debug.LogWarning("Jump sound is null!");
            }

            // Логика прыжка (опционально)
            if (rb != null)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                isGrounded = false;
            }
        }
    }

    // Обработчик движения (опционально)
    public void OnMove(InputAction.CallbackContext context)
    {
        if (rb != null)
        {
            Vector2 moveInput = context.ReadValue<Vector2>();
            Vector3 movement = new Vector3(moveInput.x, 0, moveInput.y) * moveSpeed * Time.deltaTime;
            rb.MovePosition(transform.position + movement);
        }
    }

    // Проверка касания земли
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    // Столкновение с препятствием
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hazard") && gamemanager.Instance != null)
        {
            // Воспроизводим звук смерти
            if (deathSound != null)
            {
                gamemanager.Instance.AudioManager.PlaySFX(deathSound);
            }
            else
            {
                Debug.LogWarning("Death sound is null!");
            }

            // Перезагружаем сцену с сохранением данных
            gamemanager.Instance.ReloadSceneWithPlayerData(gameObject);
        }
    }

    // Очистка данных при выходе из игры
    private void OnApplicationQuit()
    {
        if (gamemanager.Instance != null)
        {
            gamemanager.Instance.ClearSavedPlayerData();
            Debug.Log("Player data cleared on quit");
        }
    }

    // Для отладки (опционально)
    private void OnDestroy()
    {
        if (gamemanager.Instance != null && gamemanager.Instance.AudioManager != null)
        {
            // Останавливаем музыку только если это последний игрок
            // GameManager.Instance.AudioManager.StopMusic();
        }
    }
}