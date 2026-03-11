using UnityEngine;
using UnityEngine.SceneManagement;

public class FlyingObstacle : MonoBehaviour
{
    [Header("Movement Points")]
    [SerializeField] private Transform pointA;           
    [SerializeField] private Transform pointB;            

    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;           
    [SerializeField] private bool startAtPointA = true;    

    [Header("Rotation Settings")]
    [SerializeField] private bool rotateTowardsTarget = true;
    [SerializeField] private float rotationSpeed = 360f;     

    private Vector3 targetPosition;
    private Transform currentTarget;

    void Start()
    {
        if (pointA == null || pointB == null)
        {
            enabled = false;
            return;
        }

        if (startAtPointA)
        {
            transform.position = pointA.position;
            targetPosition = pointB.position;
            currentTarget = pointB;
        }
        else
        {
            transform.position = pointB.position;
            targetPosition = pointA.position;
            currentTarget = pointA;
        }
    }

    void Update()
    {
        MoveToTarget();
    }

    void MoveToTarget()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        if (rotateTowardsTarget && currentTarget != null)
        {
            Vector3 direction = (currentTarget.position - transform.position).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
        }

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            SwitchTarget();
        }
    }

    void SwitchTarget()
    {
        if (currentTarget == pointA)
        {
            currentTarget = pointB;
            targetPosition = pointB.position;
        }
        else
        {
            currentTarget = pointA;
            targetPosition = pointA.position;
        }

    }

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

    void OnDrawGizmosSelected()
    {
        if (pointA != null && pointB != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(pointA.position, pointB.position);

            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(pointA.position, 0.3f);
            Gizmos.DrawSphere(pointB.position, 0.3f);

            UnityEditor.Handles.Label(pointA.position + Vector3.up, "Точка A");
            UnityEditor.Handles.Label(pointB.position + Vector3.up, "Точка B");
        }
    }
}