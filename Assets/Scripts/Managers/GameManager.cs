using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI dogText;
    [SerializeField] private TextMeshProUGUI childrenText;
    [SerializeField] private TextMeshProUGUI wifeText;
    
    public int Money
    {
        get => money;
        set 
        {
            money = value;
            if(moneyText != null)
                moneyText.text = $"$ {money}";
        }
    }

    public int DogCount
    {
        get => dogCount;
        set 
        {
            dogCount = value;
            if (dogCount >= 3)
            {
                dogText.color = Color.green;
                dogText.text = "Вспомнил о питомце";
            } 
        }
    }
    public int WifeCount
    {
        get => wifeCount;
        set 
        {
            wifeCount = value;
            if (wifeCount >= 3)
            {
                wifeText.color = Color.green;
                wifeText.text = "Вспомнил о жене";
            } 
        }
    }
    public int ChildrenCount
    {
        get => childrenCount;
        set 
        {
            childrenCount = value;
            if (childrenCount >= 3)
            {
                childrenText.color = Color.green;
                childrenText.text = "Вспомнил о детях";
            } 
        }
    }
    private int money;
    private int dogCount;
    private int wifeCount;
    private int childrenCount;
    
    public void ReloadScene()
    {
        UIManager.Instance.ShowScreen(ScreenType.Guide);
        SceneManager.LoadScene("SampleScene");
    }

    public void AddItem(string itemTag)
    {
        switch(itemTag)
        {
            case "Dog":    
                DogCount+=1;
                break;
            case "Wife":
                WifeCount+=1;
                break;
            case "Children":
                ChildrenCount+=1;
                break;
        }
    }
}
