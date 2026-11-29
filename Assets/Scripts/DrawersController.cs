using UnityEngine;

public class DrawersController : MonoBehaviour
{
    [SerializeField] private Animation animationTarget;
    [SerializeField] private string clipName = "Drawers";

    public void PlayDrawers()
    {
        if (animationTarget == null) return;
        animationTarget.Play(clipName);
    }

    public void StopDrawers()
    {
        if (animationTarget == null) return;
        animationTarget.Stop(clipName);
    }
}