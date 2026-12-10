using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DragAndDrop : MonoBehaviour
{
    private Rigidbody rb;
    private Camera cam;
    private Vector3 offset;
    private Vector3 targetPos;
    private float zCoord;
    private bool isDragging;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    private void OnMouseDown()
    {
        zCoord = cam.WorldToScreenPoint(transform.position).z;
        offset = transform.position - GetMouseWorldPos();
        targetPos = transform.position;

        isDragging = true;
        rb.useGravity = false;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationX; 
        
    }


    private void FixedUpdate()
    {
        if (!isDragging) return;

        targetPos = GetMouseWorldPos() + offset;

        Vector3 desired = GetMouseWorldPos() + offset;
        targetPos = Vector3.Lerp(targetPos, desired, 1f - Mathf.Exp(-20f * Time.fixedDeltaTime));

        Vector3 toTarget = targetPos - rb.position;
        Vector3 desiredVelocity = Vector3.ClampMagnitude(toTarget / Time.fixedDeltaTime, 20f);
        rb.linearVelocity = desiredVelocity;
        rb.angularVelocity = Vector3.zero;
    }

    private void OnMouseUp()
    {
        isDragging = false;
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.None;
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 screen = Input.mousePosition;
        screen.z = zCoord;
        return cam.ScreenToWorldPoint(screen);
    }
}


