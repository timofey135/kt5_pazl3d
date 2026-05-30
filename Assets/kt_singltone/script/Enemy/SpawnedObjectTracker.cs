using UnityEngine;
using System.Collections.Generic;

public class ZoneSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject[] objectsToSpawn; // Массив объектов для спавна
    [SerializeField] private Vector2 zoneSize = new Vector2(10f, 10f); // Размер квадратной зоны
    [SerializeField] private bool spawnOnStart = true; // Спавнить при старте

    [Header("Spawn Limits")]
    [SerializeField] private int maxSpawnAttempts = 30; // Максимум попыток спавна
    [SerializeField] private float minDistanceBetweenObjects = 0f; // Минимальная дистанция между объектами (0 - без проверки)

    private List<GameObject> spawnedObjects = new List<GameObject>();
    private Dictionary<GameObject, int> objectToIndexMap = new Dictionary<GameObject, int>();

    private void Start()
    {
        if (spawnOnStart)
        {
            SpawnAllObjects();
        }
    }

    private void Update()
    {
        // Проверяем уничтоженные объекты и возрождаем их
        CheckAndRespawnDestroyedObjects();
    }

    private void SpawnAllObjects()
    {
        // Очищаем предыдущие списки
        ClearSpawnedObjects();

        // Спавним каждый объект из массива
        for (int i = 0; i < objectsToSpawn.Length; i++)
        {
            if (objectsToSpawn[i] != null)
            {
                SpawnObject(objectsToSpawn[i], i);
            }
            else
            {
                Debug.LogWarning($"Объект с индексом {i} в массиве objectsToSpawn не назначен!");
            }
        }
    }

    private void SpawnObject(GameObject prefab, int originalIndex)
    {
        Vector3 spawnPosition = GetRandomPositionInZone();

        // Проверяем дистанцию до других объектов если нужно
        if (minDistanceBetweenObjects > 0)
        {
            spawnPosition = GetPositionWithDistanceCheck(spawnPosition);
        }

        // Спавним объект
        GameObject newObject = Instantiate(prefab, spawnPosition, Quaternion.identity);
        newObject.transform.parent = transform; // Делаем спавнер родителем

        // Добавляем компонент для отслеживания уничтожения
        SpawnedObjectTracker tracker = newObject.AddComponent<SpawnedObjectTracker>();
        tracker.Initialize(this, originalIndex);

        // Сохраняем в списки
        spawnedObjects.Add(newObject);
        objectToIndexMap[newObject] = originalIndex;
    }

    private void CheckAndRespawnDestroyedObjects()
    {
        // Проходим по копии списка, чтобы избежать ошибок при изменении
        List<GameObject> objectsToRemove = new List<GameObject>();

        foreach (GameObject obj in spawnedObjects)
        {
            if (obj == null) // Объект уничтожен
            {
                objectsToRemove.Add(obj);
            }
        }

        // Возрождаем уничтоженные объекты
        foreach (GameObject destroyedObj in objectsToRemove)
        {
            int originalIndex = objectToIndexMap[destroyedObj];
            spawnedObjects.Remove(destroyedObj);
            objectToIndexMap.Remove(destroyedObj);

            // Возрождаем объект
            if (originalIndex < objectsToSpawn.Length && objectsToSpawn[originalIndex] != null)
            {
                SpawnObject(objectsToSpawn[originalIndex], originalIndex);
                Debug.Log($"Объект {objectsToSpawn[originalIndex].name} возрожден в новой позиции");
            }
        }
    }

    private Vector3 GetRandomPositionInZone()
    {
        // Получаем позицию спавнера как центр зоны
        Vector3 center = transform.position;

        // Генерируем случайные координаты в пределах зоны
        float randomX = center.x + Random.Range(-zoneSize.x / 2f, zoneSize.x / 2f);
        float randomZ = center.z + Random.Range(-zoneSize.y / 2f, zoneSize.y / 2f);

        return new Vector3(randomX, center.y, randomZ);
    }

    private Vector3 GetPositionWithDistanceCheck(Vector3 initialPosition)
    {
        int attempts = 0;
        Vector3 newPosition = initialPosition;
        bool validPositionFound = false;

        while (!validPositionFound && attempts < maxSpawnAttempts)
        {
            validPositionFound = true;

            foreach (GameObject obj in spawnedObjects)
            {
                if (obj != null && Vector3.Distance(newPosition, obj.transform.position) < minDistanceBetweenObjects)
                {
                    validPositionFound = false;
                    newPosition = GetRandomPositionInZone();
                    break;
                }
            }

            attempts++;
        }

        if (attempts >= maxSpawnAttempts)
        {
            Debug.LogWarning($"Не удалось найти валидную позицию после {maxSpawnAttempts} попыток");
        }

        return newPosition;
    }

    private void ClearSpawnedObjects()
    {
        // Уничтожаем все заспавненные объекты
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        spawnedObjects.Clear();
        objectToIndexMap.Clear();
    }

    // Визуализация зоны в редакторе
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(zoneSize.x, 0.1f, zoneSize.y));

        Gizmos.color = new Color(0, 1, 0, 0.2f);
        Gizmos.DrawCube(transform.position, new Vector3(zoneSize.x, 0.1f, zoneSize.y));
    }

    // Публичные методы для управления спавнером
    public void RespawnAllObjects()
    {
        ClearSpawnedObjects();
        SpawnAllObjects();
    }

    public void RespawnSpecificObject(int index)
    {
        if (index >= 0 && index < objectsToSpawn.Length && objectsToSpawn[index] != null)
        {
            // Находим и удаляем существующий объект этого типа
            foreach (var kvp in objectToIndexMap)
            {
                if (kvp.Value == index && kvp.Key != null)
                {
                    spawnedObjects.Remove(kvp.Key);
                    objectToIndexMap.Remove(kvp.Key);
                    Destroy(kvp.Key);
                    break;
                }
            }

            // Спавним новый
            SpawnObject(objectsToSpawn[index], index);
        }
    }
}