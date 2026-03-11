using UnityEngine;

public class ShowPanelOnTouch : MonoBehaviour
{
    [Header("Панель для показа")]
    [SerializeField] private GameObject infoPanel; 

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (infoPanel != null)
                infoPanel.SetActive(true);
        }
    }
}