using UnityEngine;

public class AudioManager
{
    private AudioSource backgroundMusicSource;
    private AudioSource sfxSource;
    private AudioClip currentMusic;

    // Хранение текущих значений громкости
    private float currentMusicVolume = 1f;
    private float currentSFXVolume = 1f;

    // Ключи для сохранения в PlayerPrefs
    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";

    // Конструктор - принимает готовые AudioSource компоненты
    public AudioManager(AudioSource musicSource, AudioSource sfxSource)
    {
        this.backgroundMusicSource = musicSource;
        this.sfxSource = sfxSource;

        // Загружаем сохраненные настройки громкости
        LoadVolumeSettings();
    }

    // Загрузка настроек из PlayerPrefs
    private void LoadVolumeSettings()
    {
        currentMusicVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 1f);
        currentSFXVolume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);

        SetMusicVolume(currentMusicVolume);
        SetSFXVolume(currentSFXVolume);
    }

    // Сохранение настроек в PlayerPrefs
    private void SaveVolumeSettings()
    {
        PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, currentMusicVolume);
        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, currentSFXVolume);
        PlayerPrefs.Save();
    }

    // Воспроизведение музыки
    public void PlayMusic(AudioClip clip, bool loop = true, float volume = 1f)
    {
        if (clip == null)
        {
            Debug.LogWarning("PlayMusic: clip is null");
            return;
        }

        if (currentMusic == clip && backgroundMusicSource.isPlaying) return;

        currentMusic = clip;
        backgroundMusicSource.clip = clip;
        backgroundMusicSource.loop = loop;
        backgroundMusicSource.volume = volume * currentMusicVolume;
        backgroundMusicSource.Play();

        Debug.Log($"Playing music: {clip.name}");
    }

    // Воспроизведение звукового эффекта
    public void PlaySFX(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (sfxSource == null)
        {
            Debug.LogWarning("PlaySFX: sfxSource is null");
            return;
        }

        if (clip == null)
        {
            Debug.LogWarning("PlaySFX: clip is null");
            return;
        }

        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, volume * currentSFXVolume);
    }

    // Установка громкости музыки
    public void SetMusicVolume(float volume)
    {
        currentMusicVolume = Mathf.Clamp01(volume);
        backgroundMusicSource.volume = currentMusicVolume;
        SaveVolumeSettings();

        Debug.Log($"Music volume set to: {currentMusicVolume}");
    }

    // Получение текущей громкости музыки
    public float GetMusicVolume()
    {
        return currentMusicVolume;
    }

    // Установка громкости звуковых эффектов
    public void SetSFXVolume(float volume)
    {
        currentSFXVolume = Mathf.Clamp01(volume);
        sfxSource.volume = currentSFXVolume;
        SaveVolumeSettings();

        Debug.Log($"SFX volume set to: {currentSFXVolume}");
    }

    // Получение текущей громкости SFX
    public float GetSFXVolume()
    {
        return currentSFXVolume;
    }

    // Остановка музыки
    public void StopMusic()
    {
        backgroundMusicSource.Stop();
        currentMusic = null;
        Debug.Log("Music stopped");
    }

    // Пауза музыки
    public void PauseMusic()
    {
        backgroundMusicSource.Pause();
        Debug.Log("Music paused");
    }

    // Продолжение воспроизведения музыки
    public void ResumeMusic()
    {
        backgroundMusicSource.UnPause();
        Debug.Log("Music resumed");
    }

    // Проверка, играет ли музыка
    public bool IsMusicPlaying => backgroundMusicSource.isPlaying;

    // Получение текущего проигрываемого клипа
    public AudioClip CurrentMusic => currentMusic;

    // Сброс настроек громкости к стандартным значениям
    public void ResetVolumeToDefault()
    {
        SetMusicVolume(0.75f);
        SetSFXVolume(0.75f);
        Debug.Log("Volume settings reset to default (0.75)");
    }

    // Полное отключение звука
    public void MuteAll(bool mute)
    {
        if (mute)
        {
            SetMusicVolume(0f);
            SetSFXVolume(0f);
            Debug.Log("All sound muted");
        }
        else
        {
            ResetVolumeToDefault();
            Debug.Log("All sound unmuted");
        }
    }

    // Очистка сохраненных настроек (для отладки)
    public void ClearSavedSettings()
    {
        PlayerPrefs.DeleteKey(MUSIC_VOLUME_KEY);
        PlayerPrefs.DeleteKey(SFX_VOLUME_KEY);
        PlayerPrefs.Save();
        Debug.Log("Cleared saved volume settings");
    }
}