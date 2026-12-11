using UnityEngine;
using System;
using TMPro;
using UnityEngine.Events;
public class CountDownTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField]private float remainingTime;
    public float RemainingTime 
    {   
        get{return remainingTime;}
        set
        {
            remainingTime = value;
        }
    }
    private bool isPaused;
    public bool IsPaused
    {
        set => isPaused = value;
        get => isPaused;
    }
    public UnityEvent End;
    private void Update()
    {
        if(!IsPaused)
        {
        remainingTime -= Time.deltaTime;
        if (remainingTime < 0)
        {
            IsPaused = true;
            End.Invoke();
        }
    
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timerText.text = string.Format("{00:00}:{1:00}", minutes, seconds);
        }
    }
}
