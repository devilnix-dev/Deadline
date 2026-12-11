using System.Collections.Generic;
using UnityEngine;

public class InteractionManager : Singleton<InteractionManager>
{
    [SerializeField] public int maxObjects = 1;
    private readonly HashSet<Spawner> activeObjects = new HashSet<Spawner>();
    private readonly HashSet<Spawner> workoffObjects = new HashSet<Spawner>();
    public bool IsInteractionActive => activeObjects.Count > 0;
    public int ActiveCount => activeObjects.Count;
    public bool IsFull => activeObjects.Count >= maxObjects;

    public bool TryStartInteraction(Spawner interactable)
    {
        if (interactable == null) return false;
        if (activeObjects.Contains(interactable)) return false; 
        if (activeObjects.Count >= maxObjects) return false;    
        if (workoffObjects.Contains(interactable)) return false;
        activeObjects.Add(interactable);
        workoffObjects.Add(interactable);
        return true;
    }

    public void EndInteraction(Spawner interactable)
    {
        if (interactable == null) return;
        activeObjects.Remove(interactable);
    }

    public bool IsActive(Spawner interactable)
    {
        return interactable != null && activeObjects.Contains(interactable);
    }

    public void IncreaseMaxObj(int value)
    {
        maxObjects = value;
    }
}