using UnityEngine;
using UnityEngine.Events;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject Document; 
    [SerializeField] private GameObject SpawnPoint; 
    [SerializeField] private float SpawnChance; 

    [SerializeField] private GameObject[] Items;
    public UnityEvent onClose;
    private float rollChance;  
    private Animator animator;
    private AudioSource audio;
    private int randomID;
    public void Awake()
    {
        randomID = Random.Range(0, Items.Length - 1);
        rollChance = Random.Range(0, 1f);
        animator = gameObject.GetComponent<Animator>();
        animator.speed = 0.2f; 
        audio = gameObject.GetComponent<AudioSource>();
    }
    public void Spawn()
    {
        
        
        if(rollChance >= SpawnChance)
        {
            Instantiate(Document, SpawnPoint.transform.position, SpawnPoint.transform.rotation);
        }
        else
        {
            Instantiate(Items[randomID], SpawnPoint.transform.position, SpawnPoint.transform.rotation);
        }
        onClose?.Invoke();
        
     
        if (InteractionManager.Instance != null)
        {
            InteractionManager.Instance.EndInteraction(this);
        }
    }
    public void PlaySound()
    {
        audio.Play();
    }
}
     