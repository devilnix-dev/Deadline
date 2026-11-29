using UnityEngine;
using System;
using UnityEngine.UI;
using UnityEngine.Events;
public class TriggerDirector : MonoBehaviour
{
    [SerializeField] private GameObject DocumentShelf;
    [SerializeField] private GameObject Timer;

    [SerializeField] private GameObject UpgradeUI;
    [SerializeField] private GameObject GameOverUI;

    [SerializeField] private GameObject WinUI;
    [SerializeField] private GameObject PlayerUI;
    [SerializeField] private GameObject Player;
    [SerializeField] private GameObject Box;
    [SerializeField] private GameObject BoxCords;

    [SerializeField] private GameObject PlayerCords;
    public UnityEvent<int> EndQuot;
    public UnityEvent UpgradeDocumentBuy;
    public UnityEvent UpgradeQuotaTimeBuy;
    public UnityEvent UpgradeBoxBuy;
    public UnityEvent UpgradePlayerJumpBuy;

    public UnityEvent UpgradeShelfSpeedBuy;

    public UnityEvent UpgradeShelfsMaxBuy;

    public UnityEvent<int> MoneyChanged;
    public UnityEvent<int> QuotaChanged;
    private TriggerDetector DocumentTrigger;
    private CountDownTimer countDownTimer;

    private GlobalAnimatorSpeedManager speedManager;
    private UpgradeUI upgrade;
    private InteractionManager interactionManager;

    public int Money
    {
        get => money;
        set 
        {
            if (money == value) return;
            money = value;
            MoneyChanged.Invoke(money);
        }
    }

    public int MoneyTotal
    {
        get => moneyTotal;
        set
        {
            moneyTotal = value;
            EndQuot.Invoke(MoneyTotal);
        
        }
    }
    private int moneyTotal;

    public int CurrentQuota
    {
        get => currentQuota;
        set 
        {
            if (currentQuota == value) return;
            currentQuota = value;
            QuotaChanged.Invoke(currentQuota);
        }
    }
    public int QuotasMax
    {
        get => 5; 
    }

    public int DocumentsPerQuota
    {
        get => documentsPerQuota;
    }
    
    
    public float quotaTime;
    public int documentsPerQuota = 6;
    private int money;
    private int currentQuota = 1; 
    private int currentDocuments = 0;


    private void Awake()
    {
        DocumentTrigger = DocumentShelf.GetComponent<TriggerDetector>();
        countDownTimer = Timer.GetComponent<CountDownTimer>();
        speedManager = GetComponent<GlobalAnimatorSpeedManager>();
        UpgradeUI.SetActive(false);
        interactionManager = GetComponent<InteractionManager>();
        PlayerUI.SetActive(false);
    }

    private void OnEnable()
    {
        DocumentTrigger.OnDocumentEntered += IncreaseMoney;
    }

    private void IncreaseMoney(int value)
    {
        Money += value;
    }

    public void EndQuota()
    {  
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Debug.Log("Конец квоты");
        MoneyTotal += Money;
        
        if (money < documentsPerQuota)
        {
            GameOver();
            return;
        }
        
        if (currentQuota >= QuotasMax)
        {
            Win();
            return;
        } 
        UpgradeUI.SetActive(true);
        PlayerUI.SetActive(false);
    }

    public void StartQuota()
    {
        
        documentsPerQuota += 3; //3
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        countDownTimer.RemainigTime = quotaTime; //quotaTime 

        Money = 0;
        CurrentQuota+=1;
        PlayerUI.SetActive(true);
        QuotaChanged?.Invoke(currentQuota);
        MoneyChanged?.Invoke(money);
        UpgradeUI.SetActive(false);
        Player.transform.position = PlayerCords.transform.position;
        Player.transform.rotation = PlayerCords.transform.rotation;
    }
    private void Win()
    {
        WinUI.SetActive(true);
        WinUI.GetComponent<WinGame>().Win();
    }
    private void GameOver()
    {
        GameOverUI.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    public void UpgradeDocument(int price)
    {
        if(MoneyTotal - price < 0) return;
        MoneyTotal -= price;
        documentsPerQuota -= 10;
        UpgradeDocumentBuy.Invoke();
    }
    
    public void UpgradeQuotaTime(int price)
    {
        if(MoneyTotal - price < 0) return;
        MoneyTotal -= price;
        quotaTime += 30f;
        UpgradeQuotaTimeBuy.Invoke();
    }

    public void UpgradePlayerJump(int price)
    {
        if(MoneyTotal - price < 0) return;
        MoneyTotal -= price;
        Player.GetComponent<Controller3D>().m_jumpForce += 5f;
        UpgradePlayerJumpBuy.Invoke();
    }

    public void UpgradeBox(int price)
    {
        if(MoneyTotal - price < 0) return;
        MoneyTotal -= price;
        Box.transform.position = BoxCords.transform.position;
        UpgradeBoxBuy.Invoke();
    }

    public void UpgradeShelfsMax(int price)
    {
        if(MoneyTotal - price < 0) return;
        MoneyTotal -= price;
        interactionManager.maxObjects = 5;
        UpgradeShelfsMaxBuy.Invoke();
    }

    public void UpgradeShelfSpeed(int price)
    {
        if(MoneyTotal - price < 0) return;
        MoneyTotal -= price;
        speedManager.SetGlobalSpeed(0.75f);
        UpgradeShelfSpeedBuy.Invoke();
    }
}
