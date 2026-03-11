using UnityEngine;

public class SimpleCameraFixedAxes : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField] private bool fixX = false;
    [SerializeField] private float fixedX = 0f;

    [SerializeField] private bool fixY = false;
    [SerializeField] private float fixedY = 0f;

    [SerializeField] private bool fixZ = false;
    [SerializeField] private float fixedZ = 0f;

    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = Vector3.zero;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 newPosition = target.position + offset;

        if (fixX) newPosition.x = fixedX;
        if (fixY) newPosition.y = fixedY;
        if (fixZ) newPosition.z = fixedZ;

        transform.position = Vector3.Lerp(transform.position, newPosition, smoothSpeed * Time.deltaTime);
    }

    public void Set2DSideScroller() 
    {
        fixX = true; fixedX = 0f;     
        fixY = false;                  
        fixZ = true; fixedZ = -10f;    
        offset = new Vector3(0, 2, 0);
    }

    public void SetTopDown()
    {
        fixX = false;                 
        fixY = true; fixedY = 15f;   
        fixZ = false;                
        offset = Vector3.zero;
    }

    public void SetFirstPerson() 
    {
        fixX = false;
        fixY = false;
        fixZ = false;
        offset = new Vector3(0, 1.5f, 0); 
    }
}