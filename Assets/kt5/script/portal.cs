using UnityEngine;
using System.Collections.Generic;

public class PairedPortal : MonoBehaviour
{
    [SerializeField] private GameObject enterPoint;
    [SerializeField] private GameObject exitPoint;    

    [SerializeField] private string[] teleportableTags = new string[] { "Player", "Enemy", "Box" };
    [SerializeField] private float teleportCooldown = 2.0f;

    private Dictionary<GameObject, float> cooldowns = new Dictionary<GameObject, float>();

    void OnTriggerEnter(Collider other)
    {
        if (exitPoint == null)
        {
            return;
        }

        foreach (string tag in teleportableTags)
        {
            if (other.CompareTag(tag))
            {
                TryTeleport(other.gameObject);
                break;
            }
        }
    }

    void TryTeleport(GameObject obj)
    {

        if (cooldowns.ContainsKey(obj))
        {
            float timeSinceLastTeleport = Time.time - cooldowns[obj];
            if (timeSinceLastTeleport < teleportCooldown)
            {
                return;
            }
        }

        obj.transform.position = exitPoint.transform.position;



        cooldowns[obj] = Time.time;

    }

    void OnDrawGizmos()
    {
        Collider col = GetComponent<Collider>();
        if (col != null && col.isTrigger)
        {
            Gizmos.color = new Color(0, 0.8f, 1, 0.3f);
            Gizmos.DrawCube(col.bounds.center, col.bounds.size);

            UnityEditor.Handles.Label(col.bounds.center + Vector3.up * 2, "ТОЧКА ВХОДА");
        }

        if (exitPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(exitPoint.transform.position, 0.5f);
            Gizmos.DrawLine(transform.position, exitPoint.transform.position);

            UnityEditor.Handles.Label(exitPoint.transform.position + Vector3.up, "ТОЧКА ВЫХОДА");
        }
    }
}