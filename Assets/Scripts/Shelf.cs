using System;
using UnityEngine;
using UnityEngine.Events;

public class Shelf : MonoBehaviour
{
    [SerializeField] private string ItemTag;
    [SerializeField] private GameObject PosObj1;
    [SerializeField] private GameObject PosObj2;
    [SerializeField] private GameObject PosObj3;

    public UnityEvent IncreaseObj;

    public Action<int> OnItemEntered;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(ItemTag))
        {
            var drag = other.GetComponent<DragAndDrop>();
            if (drag != null)
            {
                
                var rb = other.GetComponent<Rigidbody>();
                var si = other.GetComponent<ShelfItem>();
                
                if (rb != null)
                {
                    //rb.isKinematic = false;
                    rb.useGravity = true;
                    if(si.ItemID == 1)
                    {
                        rb.transform.position = PosObj1.transform.position;
                        rb.transform.rotation = PosObj1.transform.rotation;
                      
                    }
                    else if(si.ItemID == 2)
                    {
                        rb.transform.position = PosObj2.transform.position;
                        rb.transform.rotation = PosObj2.transform.rotation;
                        
                    }
                    else if(si.ItemID == 3)
                    {
                        rb.transform.position = PosObj3.transform.position;
                        rb.transform.rotation = PosObj3.transform.rotation;
                       
                    }
                    Destroy(drag);
                    
                }
                rb.constraints = RigidbodyConstraints.FreezeAll;
                Debug.Log($"[DragAndDrop] OnMouseDown on {name}");
                OnItemEntered?.Invoke(si.ItemID);
                IncreaseObj.Invoke();
            }
        }
    }
}
