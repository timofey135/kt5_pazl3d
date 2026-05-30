using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class gamemanager : MonoBehaviour
{
    #region Singleton
    private static gamemanager _instance;
    public static gamemanager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<gamemanager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("GameManager");
                    _instance = go.AddComponent<gamemanager>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }
    #endregion

    #region Audio Components
    private AudioManager _audioManager;
    private AudioSource _backgroundMusicSource;
    private AudioSource _sfxSource;
    #endregion

    #region Player Data
    private Dictionary<string, object> savedPlayerData = new Dictionary<string, object>();
    private GameObject playerInstance;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeAudioSources();
        _audioManager = new AudioManager(_backgroundMusicSource, _sfxSource);

        Debug.Log("GameManager initialized");
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    #endregion

    #region Audio Initialization
    private void InitializeAudioSources()
    {
        GameObject musicGO = new GameObject("BackgroundMusic");
        musicGO.transform.SetParent(transform);
        _backgroundMusicSource = musicGO.AddComponent<AudioSource>();
        _backgroundMusicSource.loop = true;
        _backgroundMusicSource.playOnAwake = false;
        DontDestroyOnLoad(musicGO);

        GameObject sfxGO = new GameObject("SFX");
        sfxGO.transform.SetParent(transform);
        _sfxSource = sfxGO.AddComponent<AudioSource>();
        _sfxSource.playOnAwake = false;
        DontDestroyOnLoad(sfxGO);

        Debug.Log("Audio sources initialized");
    }
    #endregion

    #region Scene Management
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"Scene loaded: {scene.name}");

        if (savedPlayerData.Count > 0 && playerInstance == null)
        {
            RestorePlayerData();
        }
    }

    public void ReloadScene()
    {
        Debug.Log("Reloading scene without saving player data");
        ClearSavedPlayerData();
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    public void ReloadSceneWithPlayerData(GameObject player)
    {
        Debug.Log("Reloading scene with player data preservation");

        if (player != null)
        {
            SavePlayerData(player);
            playerInstance = player;
        }

        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    public void LoadScene(string sceneName, bool preservePlayerData = false)
    {
        Debug.Log($"Loading scene: {sceneName}, preservePlayerData: {preservePlayerData}");

        if (!preservePlayerData)
        {
            ClearSavedPlayerData();
        }

        SceneManager.LoadScene(sceneName);
    }

    public string GetCurrentSceneName()
    {
        return SceneManager.GetActiveScene().name;
    }
    #endregion

    #region Player Data Management
    private void SavePlayerData(GameObject player)
    {
        if (player == null)
        {
            Debug.LogWarning("Cannot save player data: player is null");
            return;
        }

        savedPlayerData.Clear();

        savedPlayerData["position"] = player.transform.position;
        savedPlayerData["rotation"] = player.transform.rotation;
        savedPlayerData["localScale"] = player.transform.localScale;
        savedPlayerData["active"] = player.activeSelf;

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            savedPlayerData["velocity"] = rb.linearVelocity;
            savedPlayerData["angularVelocity"] = rb.angularVelocity;
        }

        Debug.Log($"Player data saved. Position: {player.transform.position}, Data count: {savedPlayerData.Count}");
    }

    private void RestorePlayerData()
    {
        if (playerInstance == null)
        {
            playerInstance = GameObject.FindGameObjectWithTag("Player");
            if (playerInstance == null)
            {
                Debug.LogWarning("Player not found in scene after reload");
                ClearSavedPlayerData();
                return;
            }
        }

        Debug.Log($"Restoring player data for: {playerInstance.name}");

        if (savedPlayerData.ContainsKey("position"))
        {
            playerInstance.transform.position = (Vector3)savedPlayerData["position"];
            Debug.Log($"Restored position: {playerInstance.transform.position}");
        }

        if (savedPlayerData.ContainsKey("rotation"))
        {
            playerInstance.transform.rotation = (Quaternion)savedPlayerData["rotation"];
        }

        if (savedPlayerData.ContainsKey("localScale"))
        {
            playerInstance.transform.localScale = (Vector3)savedPlayerData["localScale"];
        }

        if (savedPlayerData.ContainsKey("active"))
        {
            playerInstance.SetActive((bool)savedPlayerData["active"]);
        }

        Rigidbody rb = playerInstance.GetComponent<Rigidbody>();
        if (rb != null)
        {
            if (savedPlayerData.ContainsKey("velocity"))
            {
                rb.linearVelocity = (Vector3)savedPlayerData["velocity"];
            }
            if (savedPlayerData.ContainsKey("angularVelocity"))
            {
                rb.angularVelocity = (Vector3)savedPlayerData["angularVelocity"];
            }
        }

        Debug.Log("Player data restored successfully");
    }

    public void ClearSavedPlayerData()
    {
        savedPlayerData.Clear();
        playerInstance = null;
        Debug.Log("Saved player data cleared");
    }

    public bool HasSavedPlayerData()
    {
        return savedPlayerData.Count > 0;
    }
    #endregion

    #region Public Properties
    public AudioManager AudioManager
    {
        get
        {
            if (_audioManager == null)
            {
                Debug.LogError("AudioManager is not initialized!");
            }
            return _audioManager;
        }
    }

    public AudioSource BackgroundMusicSource => _backgroundMusicSource;
    public AudioSource SFXSource => _sfxSource;
    #endregion

    #region Debug & Utility
    private void OnDestroy()
    {
        Debug.Log("GameManager is being destroyed");
    }

    [ContextMenu("Debug/Clear Saved Player Data")]
    private void DebugClearSavedData()
    {
        ClearSavedPlayerData();
        Debug.Log("Cleared saved player data from context menu");
    }

    [ContextMenu("Debug/Print Current Scene")]
    private void DebugPrintCurrentScene()
    {
        Debug.Log($"Current scene: {GetCurrentSceneName()}");
    }

    [ContextMenu("Debug/Print Audio Status")]
    private void DebugPrintAudioStatus()
    {
        if (_audioManager != null)
        {
            Debug.Log($"Music Volume: {_audioManager.GetMusicVolume()}, Is Playing: {_audioManager.IsMusicPlaying}");
            Debug.Log($"SFX Volume: {_audioManager.GetSFXVolume()}");
        }
        else
        {
            Debug.LogWarning("AudioManager is null");
        }
    }
    #endregion
}