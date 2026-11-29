using UnityEngine;
using System;

public class TriggerDetector : MonoBehaviour
{
    [SerializeField] private string targetTag = "Document";

    public Action<int> OnDocumentEntered;

    private void OnTriggerEnter(Collider other)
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
                OnDocumentEntered?.Invoke(1);
            }
        }
    }
}
