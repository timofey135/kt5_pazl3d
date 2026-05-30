using UnityEngine;

public class SpawnedObjectTracker : MonoBehaviour
{
    private ZoneSpawner spawner;
    private int originalIndex;
    private string uniqueId;

    public void Initialize(ZoneSpawner spawnerRef, int index, string id = null)
    {
        spawner = spawnerRef;
        originalIndex = index;
        uniqueId = string.IsNullOrEmpty(id) ? System.Guid.NewGuid().ToString() : id;
    }

    private void OnDestroy()
    {
        if (spawner != null)
        {
            Debug.Log($"Объект {gameObject.name} (ID: {uniqueId}) уничтожен, будет возрожден");
        }
    }

    public string GetUniqueId()
    {
        return uniqueId;
    }

    public int GetOriginalIndex()
    {
        return originalIndex;
    }
}