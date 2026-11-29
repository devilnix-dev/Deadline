using UnityEngine;

public class ForceSpawn : MonoBehaviour
{
    [SerializeField] private float minForce = 4f;
    [SerializeField] private float maxForce = 8f;

    [SerializeField] private float minSpinForce = 0f;
    [SerializeField] private float maxSpinForce = 1.5f;
    private float force;
    private float spinForce;
    
    void Awake()
    {
        force = Random.Range(minForce, maxForce);
        spinForce = Random.Range(minSpinForce, maxSpinForce);
        var rb = GetComponent<Rigidbody>();
        rb.AddRelativeForce(Vector3.forward * force, ForceMode.Impulse);
        rb.AddTorque(Random.onUnitSphere * spinForce, ForceMode.Impulse);
    }

}
