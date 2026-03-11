using UnityEngine;

public class SimpleButtonTrigger : MonoBehaviour
{
    public GameObject infoPanel;  // Панель с текстом

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (infoPanel != null)
                infoPanel.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (infoPanel != null)
                infoPanel.SetActive(false);
        }
    }
}