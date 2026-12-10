using UnityEngine;
using System.Collections.Generic;

public class GlobalAnimatorSpeedManager : Singleton<GlobalAnimatorSpeedManager>
{
    private List<Animator> allAnimators = new List<Animator>();

    private void Awake()
    {
        base.Awake();
    }

    void Start()
    {
        var shelfes = GameObject.FindGameObjectsWithTag("Shelf");
        foreach (GameObject shelf in shelfes)
        {
            Animator anim = shelf.GetComponent<Animator>();
            if (anim != null)
            {
                allAnimators.Add(anim);
            }
        }
    }

    public void SetGlobalSpeed(float newSpeed)
    {
        foreach (Animator anim in allAnimators)
        {
            if (anim != null)
            {
                anim.speed = newSpeed;
            }
        }
    }
}