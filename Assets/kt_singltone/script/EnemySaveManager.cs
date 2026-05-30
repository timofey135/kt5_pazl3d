using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class EnemySaveManager : MonoBehaviour
{
    public static EnemySaveManager Instance { get; private set; }

    [System.Serializable]
    public class EnemyData
    {
        public float x, y, z;
        public int colorIndex;
        public string enemyId;
    }

    [System.Serializable]
    public class SaveData
    {
        public List<EnemyData> enemies = new List<EnemyData>();
    }

    private string savePath;
    private List<EnemyData> savedEnemies = new List<EnemyData>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            savePath = Path.Combine(Application.persistentDataPath, "enemies.json");
            LoadAllEnemies();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveEnemy(Vector3 position, int colorIndex, string enemyId)
    {
        // Удаляем старые данные об этом враге, если они есть
        savedEnemies.RemoveAll(e => e.enemyId == enemyId);

        // Сохраняем нового врага
        EnemyData newEnemy = new EnemyData
        {
            x = position.x,
            y = position.y,
            z = position.z,
            colorIndex = colorIndex,
            enemyId = enemyId
        };

        savedEnemies.Add(newEnemy);
        SaveToFile();
    }

    public List<EnemyData> GetAllSavedEnemies()
    {
        return new List<EnemyData>(savedEnemies);
    }

    public void ClearAllEnemies()
    {
        savedEnemies.Clear();
        SaveToFile();
    }

    private void SaveToFile()
    {
        SaveData saveData = new SaveData();
        saveData.enemies = savedEnemies;

        string json = JsonUtility.ToJson(saveData, true);
        File.WriteAllText(savePath, json);
        Debug.Log($"Saved {savedEnemies.Count} enemies to {savePath}");
    }

    private void LoadAllEnemies()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);
            savedEnemies = saveData.enemies;
            Debug.Log($"Loaded {savedEnemies.Count} enemies from save");
        }
        else
        {
            savedEnemies = new List<EnemyData>();
            Debug.Log("No save file found");
        }
    }

    // Опционально: сохранение в PlayerPrefs вместо JSON
    private void SaveToPlayerPrefs()
    {
        SaveData saveData = new SaveData();
        saveData.enemies = savedEnemies;
        string json = JsonUtility.ToJson(saveData);
        PlayerPrefs.SetString("SavedEnemies", json);
        PlayerPrefs.Save();
    }

    private void LoadFromPlayerPrefs()
    {
        if (PlayerPrefs.HasKey("SavedEnemies"))
        {
            string json = PlayerPrefs.GetString("SavedEnemies");
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);
            savedEnemies = saveData.enemies;
        }
    }
}