using UnityEngine;
using System;
using UnityEngine.Events;

public class TriggerDetector : MonoBehaviour
{
    [SerializeField] private string targetTag = "Document";

    public UnityEvent OnDocumentEntered;

    private void OnTriggerEnter(Collider other)
    {
        CountDocument(other);
    }

    private void CountDocument(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            var drag = other.GetComponent<DragAndDrop>();
            if (drag != null)
            {
                
                var rb = other.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = false;
                    rb.useGravity = true;    
                }
                Destroy(drag);
                OnDocumentEntered.Invoke();
            }
        }
    }
}
