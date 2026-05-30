using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    // Статическая ссылка на экземпляр
    public static MusicPlayer Instance { get; private set; }

    private AudioSource audioSource;

    private void Awake()
    {
        // Реализация синглтона
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject); // Уничтожить дубликат
            return;
        }

        Instance = this;
        audioSource = GetComponent<AudioSource>();

        // Сохранять объект при переключении сцен
        DontDestroyOnLoad(this.gameObject);
    }

    // Метод для управления звуком из других скриптов
    public void PlayMusic()
    {
        if (!audioSource.isPlaying)
            audioSource.Play();
    }
}
