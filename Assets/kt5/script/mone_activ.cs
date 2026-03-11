using UnityEngine;

public class mone_activ : MonoBehaviour
{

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
