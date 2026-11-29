using UnityEngine;
using System;
using TMPro;
using UnityEngine.Events;
public class CountDownTimer : MonoBehaviour
{
    [SerializeField] private float remainigTime;
    [SerializeField] private TextMeshProUGUI timerText;
    public UnityEvent End;
    public float RemainigTime
    {
        get => remainigTime;
        set => remainigTime = value;
    }

    public event Action OnTimeOver;

    private void Update()
    {
        remainigTime -= Time.deltaTime;
        if (remainigTime < 0)
        {
            remainigTime = 1000;
            End.Invoke();
        }
    
        int minutes = Mathf.FloorToInt(remainigTime / 60);
        int seconds = Mathf.FloorToInt(remainigTime % 60);
        timerText.text = string.Format("{00:00}:{1:00}", minutes, seconds);

    }
}
