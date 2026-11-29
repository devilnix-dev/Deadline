using UnityEngine;
using System.Collections.Generic;

public class GlobalAnimatorSpeedManager : MonoBehaviour
{
    private List<Animator> allAnimators = new List<Animator>();

    void Start()
    {
        Animator[] foundAnimators = FindObjectsByType<Animator>();
        allAnimators.AddRange(foundAnimators);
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