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

    public UnityEvent<ItemID> OnItemEntered;

    private void OnTriggerEnter(Collider other)
    {
        ItemCheck(other);
    }

    private void ItemCheck(Collider other)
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
                    switch (si.ItemID)
                    {
                        case ItemID.Left:
                            rb.transform.position = PosObj1.transform.position;
                            rb.transform.rotation = PosObj1.transform.rotation;
                        break;
                        case ItemID.Midle:
                            rb.transform.position = PosObj2.transform.position;
                            rb.transform.rotation = PosObj2.transform.rotation;
                        break;
                        case ItemID.Right:
                            rb.transform.position = PosObj3.transform.position;
                            rb.transform.rotation = PosObj3.transform.rotation;
                        break;
                    }
                    drag.enabled = false;
                    
                }
                rb.constraints = RigidbodyConstraints.FreezeAll;
            }
        }
    }
}
