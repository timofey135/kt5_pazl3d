using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SceneReloader : MonoBehaviour
{
    [SerializeField] private string reloadActionName = "Reload"; // Название действия в Input Action Asset

    // Метод, который будет вызываться через Input System
    public void OnReload(InputAction.CallbackContext context)
    {
        // Проверяем, что действие только что началось (нажатие кнопки)
        if (context.started)
        {
            ReloadCurrentScene();
        }
    }

    private void ReloadCurrentScene()
    {
        // Получаем индекс текущей активной сцены
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        // Перезагружаем сцену
        SceneManager.LoadScene(currentSceneIndex);

        Debug.Log($"Сцена {currentSceneIndex} перезагружена");
    }
}