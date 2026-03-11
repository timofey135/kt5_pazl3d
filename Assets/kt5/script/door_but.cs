using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SmartDoorPlate : MonoBehaviour
{
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private string boolParamName = "isOpen";
    [SerializeField] private float animationBuffer = 0.2f;


    [SerializeField] private List<string> targetTags = new List<string> { "Player", "box" }; 
    [SerializeField] private bool checkForAllTags = false;

    private bool isAnimating = false;
    private bool plateActivated = false;
    private HashSet<string> objectsOnPlate = new HashSet<string>();

    void Start()
    {
        if (doorAnimator != null)
        {
            doorAnimator.SetBool(boolParamName, true); 
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (IsValidTag(other.tag))
        {
            objectsOnPlate.Add(other.tag);

            UpdatePlateState();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (IsValidTag(other.tag))
        {
            objectsOnPlate.Remove(other.tag);

            UpdatePlateState();
        }
    }

    void UpdatePlateState()
    {
        bool shouldBeActive = CheckIfActivated();

        if (shouldBeActive != plateActivated && !isAnimating)
        {
            StartCoroutine(SetDoorState(!shouldBeActive));
        }
    }

    bool CheckIfActivated()
    {
        if (objectsOnPlate.Count == 0) return false;

        if (checkForAllTags)
        {
            foreach (string tag in targetTags)
            {
                if (!objectsOnPlate.Contains(tag))
                    return false;
            }
            return true;
        }
        else
        {
            foreach (string tag in targetTags)
            {
                if (objectsOnPlate.Contains(tag))
                    return true;
            }
            return false;
        }
    }

    bool IsValidTag(string tag)
    {
        return targetTags.Contains(tag);
    }

    IEnumerator SetDoorState(bool close)
    {
        isAnimating = true;

        doorAnimator.SetBool(boolParamName, close);

        AnimatorStateInfo stateInfo = doorAnimator.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(stateInfo.length + animationBuffer);

        isAnimating = false;
        plateActivated = !close; 

        bool shouldBeActive = CheckIfActivated();
        if (shouldBeActive != plateActivated)
        {
            StartCoroutine(SetDoorState(!shouldBeActive));
        }
    }

    void OnDrawGizmos()
    {
        Collider col = GetComponent<Collider>();
        if (col != null && col.isTrigger)
        {
            if (isAnimating)
                Gizmos.color = Color.yellow;
            else if (plateActivated)
                Gizmos.color = Color.green;
            else
                Gizmos.color = Color.red;

            Gizmos.DrawWireCube(col.bounds.center, col.bounds.size);

            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.white;
            style.fontSize = 12;
            UnityEditor.Handles.Label(col.bounds.center + Vector3.up * 2,
                $"Tags: {string.Join(", ", targetTags)}", style);
        }
    }
}