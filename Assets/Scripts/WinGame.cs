using TMPro;
using UnityEngine;

public class WinGame : MonoBehaviour
{
 
    [SerializeField] private TextMeshProUGUI Woman;
    [SerializeField] private TextMeshProUGUI Children;
    [SerializeField] private TextMeshProUGUI Dog;

    
    private int woman;
    private int children;
    private int dog;


    public void UpdateWoman()
    {
        woman+=1;
    }
    public void UpdateChildren()
    {
        children+=1;
    }
    public void UpdateDog()
    {
        dog+=1;
    }
    public void Win()
    {
        if (woman >= 3)
        {
            Woman.color = Color.green;
            Woman.text = "Вспомнил о жене";
        }
        if (children >= 3)
        {
            Children.color = Color.green;
            Woman.text = "Вспомнил о жене";
        }
        if (dog >= 3)
        {
            Dog.color = Color.green;
            Dog.text = "Вспомнил о жене";
        }
    }
}
