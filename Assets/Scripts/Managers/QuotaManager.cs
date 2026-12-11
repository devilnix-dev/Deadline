using TMPro;
using UnityEngine;

public class QuotaManager : Singleton<QuotaManager>
{
    [SerializeField] private QuotaInfo quotaInfo;
    [SerializeField] private TextMeshProUGUI documentText;
    [SerializeField] private TextMeshProUGUI quotaText;
    [SerializeField] private Transform PlayerPos;
    [SerializeField] private CountDownTimer quotaTimer;
    public int CurrentQuota {get{return currentQuota;}}
    public int MaxQuotas { get{ return quotaInfo.MaxQuotas;}}
    public int CurrentDocuments
    {
        get => currentDocuments;
        set
        {
            currentDocuments = value;
            if (documentText != null)
                documentText.text = $"Документов {CurrentDocuments} из {documentsPerQuota}";
        }
    }
    public int documentsPerQuota;
    public float QuotaTime
    {
        get => quotaTime;
        set{
            quotaTime = value;
            quotaTimer.RemainingTime = quotaTime;
            }
    }
    private float quotaTime;
    private int currentDocuments;
    private int currentQuota = 1;
    private void Start()
    {
        quotaTime = quotaInfo.Time;
        quotaTimer.RemainingTime = quotaTime;
        documentsPerQuota = quotaInfo.documentsPerQuota;
    }
    public void EndQuota()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        if (currentDocuments < documentsPerQuota)
        {
            UIManager.Instance.ShowScreen(ScreenType.GameOver);
            return;
        }
        if (currentQuota >= MaxQuotas)
        {
            UIManager.Instance.ShowScreen(ScreenType.GameWin);
            return;
        } 

        GameManager.Instance.Money += currentDocuments;
        UIManager.Instance.ShowScreen(ScreenType.Upgrade);
    }
    public void StartQuota()
    {
        Controller3D.Instance.transform.position = PlayerPos.position;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        documentsPerQuota += quotaInfo.documentsIncrease;
        quotaTimer.RemainingTime = quotaTime;
        CurrentDocuments = 0;
        currentQuota += 1;
        quotaText.text =$"День {currentQuota} из {MaxQuotas}";
        UIManager.Instance.HideScreen(ScreenType.Upgrade);      
    } 

    public void AddDocument(int value)
    {
        CurrentDocuments += value;
    }
}
