using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using System.Collections;

public class AdvancedVolumeSlider : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string mixerParameter = "MasterVolume";

    [Header("UI Settings")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Text volumeText;
    [SerializeField] private string textFormat = "F0";

    [Header("Save Settings")]
    [SerializeField] private string saveKey = "MasterVolume";
    [SerializeField][Range(0f, 1f)] private float defaultValue = 0.75f;

    [Header("Smooth Settings")]
    [SerializeField] private bool smoothVolume = false;
    [SerializeField] private float smoothTime = 0.1f;

    private float currentVolume;
    private float targetVolume;
    private Coroutine smoothCoroutine;
    private bool parameterExists = false;

    private void Awake()
    {
        if (volumeSlider == null)
            volumeSlider = GetComponent<Slider>();

        currentVolume = PlayerPrefs.GetFloat(saveKey, defaultValue);
        targetVolume = currentVolume;

        // Проверяем существование параметра
        CheckParameterExists();
    }

    private void CheckParameterExists()
    {
        if (audioMixer == null)
        {
            Debug.LogError("AudioMixer не назначен! Пожалуйста, перетащите AudioMixer в инспектор.");
            return;
        }

        float testValue;
        parameterExists = audioMixer.GetFloat(mixerParameter, out testValue);

        if (!parameterExists)
        {
            Debug.LogError($"Параметр '{mixerParameter}' не найден в AudioMixer! " +
                          $"Убедитесь, что вы создали exposed параметр с таким именем. " +
                          $"См. инструкцию в комментариях скрипта.");

            // Попробуем найти альтернативные параметры
            TryFindAlternativeParameter();
        }
    }

    private void TryFindAlternativeParameter()
    {
        string[] commonParameters = { "MasterVolume", "MusicVolume", "SFXVolume", "Volume" };

        foreach (string param in commonParameters)
        {
            float value;
            if (audioMixer.GetFloat(param, out value))
            {
                Debug.LogWarning($"Найден альтернативный параметр: '{param}'. Рекомендуется использовать его.");
                mixerParameter = param;
                parameterExists = true;
                return;
            }
        }
    }

    private void OnEnable()
    {
        volumeSlider.onValueChanged.AddListener(OnSliderChanged);
    }

    private void Start()
    {
        volumeSlider.value = currentVolume;
        UpdateVolumeDisplay(currentVolume);

        if (!smoothVolume)
        {
            ApplyVolume(currentVolume);
        }
    }

    private void OnDisable()
    {
        volumeSlider.onValueChanged.RemoveListener(OnSliderChanged);

        if (smoothCoroutine != null)
        {
            StopCoroutine(smoothCoroutine);
            smoothCoroutine = null;
        }
    }

    private void OnSliderChanged(float value)
    {
        targetVolume = value;
        SaveVolume(value);
        UpdateVolumeDisplay(value);

        if (smoothVolume)
        {
            if (smoothCoroutine != null)
                StopCoroutine(smoothCoroutine);
            smoothCoroutine = StartCoroutine(SmoothVolumeChange());
        }
        else
        {
            ApplyVolume(value);
        }
    }

    private void ApplyVolume(float value)
    {
        if (audioMixer == null) return;

        if (!parameterExists)
        {
            Debug.LogWarning($"Параметр '{mixerParameter}' не существует в AudioMixer. Громкость не применяется.");
            return;
        }

        try
        {
            float volumeValue = Mathf.Max(value, 0.0001f);
            bool success = audioMixer.SetFloat(mixerParameter, Mathf.Log10(volumeValue) * 20);

            if (success)
            {
                currentVolume = value;
            }
            else
            {
                Debug.LogError($"Не удалось установить параметр '{mixerParameter}' в AudioMixer");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Ошибка при установке громкости: {e.Message}");
        }
    }

    private void SaveVolume(float value)
    {
        PlayerPrefs.SetFloat(saveKey, value);
        PlayerPrefs.Save();
    }

    private void UpdateVolumeDisplay(float value)
    {
        if (volumeText != null)
        {
            float percentage = value * 100;
            volumeText.text = percentage.ToString(textFormat) + "%";
        }
    }

    private IEnumerator SmoothVolumeChange()
    {
        float startVolume = currentVolume;
        float elapsedTime = 0f;

        while (elapsedTime < smoothTime)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / smoothTime;
            float smoothValue = Mathf.Lerp(startVolume, targetVolume, t);
            ApplyVolume(smoothValue);
            yield return null;
        }

        ApplyVolume(targetVolume);
        smoothCoroutine = null;
    }

    // Публичные методы
    public void SetVolume(float value)
    {
        volumeSlider.value = Mathf.Clamp01(value);
    }

    public float GetVolume()
    {
        return PlayerPrefs.GetFloat(saveKey, defaultValue);
    }

    public void ResetToDefault()
    {
        SetVolume(defaultValue);
    }

    public void Mute(bool mute)
    {
        if (mute)
        {
            PlayerPrefs.SetFloat(saveKey + "_Temp", volumeSlider.value);
            SetVolume(0f);
        }
        else
        {
            float tempVolume = PlayerPrefs.GetFloat(saveKey + "_Temp", defaultValue);
            SetVolume(tempVolume);
        }
    }

    // Метод для принудительной проверки параметров
    [ContextMenu("Debug AudioMixer Parameters")]
    private void DebugParameters()
    {
        CheckParameterExists();
    }
}