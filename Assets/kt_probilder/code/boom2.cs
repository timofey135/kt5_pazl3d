using UnityEngine;

public class lunka_boom : MonoBehaviour
{
    [SerializeField] private ParticleSystem hitParticleSystem; // Партикл система для проигрывания
    [SerializeField] private bool playOnAnyTrigger = true; // Проигрывать при любом триггере
    [SerializeField] private string[] targetTags = { "Ball" }; // Теги объектов, на которые реагировать
    [SerializeField] private AudioClip hitSound; // Звук при активации
    [SerializeField] private float soundVolume = 1f; // Громкость звука

    private ParticleSystem activeParticleSystem;
    private AudioSource audioSource;

    void Start()
    {
        // Если партикл система не назначена в инспекторе, пробуем найти на дочерних объектах
        if (hitParticleSystem == null)
        {
            hitParticleSystem = GetComponentInChildren<ParticleSystem>();
        }

        // Создаем копию партикл системы, чтобы можно было проигрывать несколько раз
        if (hitParticleSystem != null)
        {
            activeParticleSystem = hitParticleSystem;
        }
        else
        {
            Debug.LogWarning("Particle system not assigned for hole: " + gameObject.name);
        }

        // Настраиваем AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && hitSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.volume = soundVolume;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Проверяем, нужно ли реагировать на этот объект по тегу
        if (!ShouldReactToObject(other))
            return;

        // Проигрываем партикл систему
        PlayParticleEffect();

        // Проигрываем звук
        PlaySound();

        // Опционально: можно добавить дополнительные эффекты
        Debug.Log("Object " + other.name + " entered the hole! Playing particles and sound.");
    }

    private bool ShouldReactToObject(Collider other)
    {
        if (!playOnAnyTrigger)
            return false;

        // Если массив тегов пуст, реагируем на все объекты
        if (targetTags == null || targetTags.Length == 0)
            return true;

        // Проверяем, есть ли тег объекта в списке разрешенных
        foreach (string tag in targetTags)
        {
            if (other.CompareTag(tag))
                return true;
        }

        return false;
    }

    private void PlayParticleEffect()
    {
        if (activeParticleSystem == null)
            return;

        // Останавливаем текущее воспроизведение
        activeParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);

        // Перезапускаем партиклы
        activeParticleSystem.Play();
    }

    private void PlaySound()
    {
        if (hitSound == null || audioSource == null)
            return;

        // Проигрываем звук
        audioSource.PlayOneShot(hitSound, soundVolume);
    }

    // Опционально: публичный метод для ручного вызова эффекта
    public void TriggerParticleEffect()
    {
        PlayParticleEffect();
        PlaySound();
    }

    // Опционально: метод для смены партикл системы во время игры
    public void SetParticleSystem(ParticleSystem newParticleSystem)
    {
        activeParticleSystem = newParticleSystem;
    }

    // Метод для смены звука
    public void SetHitSound(AudioClip newSound)
    {
        hitSound = newSound;
    }
}