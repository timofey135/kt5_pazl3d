using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class BarrierPlacer : MonoBehaviour
{
    [SerializeField] private GameObject barrierPrefab;
    [SerializeField] private NavMeshSurface terrainMesh;
    [SerializeField] private Camera viewCamera;

    private readonly Stack<GameObject> barrierStack = new Stack<GameObject>();
    private readonly List<GameObject> barrierList = new List<GameObject>();

    private void Update()
    {
        ProcessMousePlacement();
        ProcessKeyboardCommands();
    }

    private void ProcessMousePlacement()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Ray sightRay = viewCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(sightRay, out RaycastHit terrainHit))
            PlaceNewBarrier(terrainHit.point);
    }

    private void ProcessKeyboardCommands()
    {
        if (Input.GetKeyDown(KeyCode.T))
            RemoveTopBarrier();

        if (Input.GetKeyDown(KeyCode.Y))
            WipeAllBarriers();
    }

    private void PlaceNewBarrier(Vector3 location)
    {
        GameObject freshBarrier = Instantiate(barrierPrefab, location, Quaternion.identity);
        SetupCuttingFeature(freshBarrier);

        barrierStack.Push(freshBarrier);
        barrierList.Add(freshBarrier);

        RefreshNavMesh();
    }

    private void SetupCuttingFeature(GameObject target)
    {
        NavMeshObstacle cutter = target.GetComponent<NavMeshObstacle>() ?? target.AddComponent<NavMeshObstacle>();
        cutter.carving = true;
    }

    private void RemoveTopBarrier()
    {
        if (barrierStack.Count == 0) return;

        GameObject latest = barrierStack.Pop();
        barrierList.Remove(latest);

        if (latest != null)
            Destroy(latest);

        RefreshNavMesh();
    }

    private void WipeAllBarriers()
    {
        while (barrierStack.Count > 0)
        {
            GameObject barrier = barrierStack.Pop();
            if (barrier != null)
                Destroy(barrier);
        }

        barrierList.Clear();
        RefreshNavMesh();
    }

    private void RefreshNavMesh()
    {
        terrainMesh?.BuildNavMesh();
    }
}