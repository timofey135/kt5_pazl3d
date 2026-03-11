using UnityEngine;
using UnityEngine.SceneManagement;

public class die_zone : MonoBehaviour
{


    void OnTriggerEnter(Collider other)
    {
      
        if (other.CompareTag("Player"))
        {
            RestartLevel();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
       
        if (collision.gameObject.CompareTag("Player"))
        {
            RestartLevel();
        }
    }

    void RestartLevel()
    {

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
