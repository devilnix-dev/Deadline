using TMPro;
using UnityEngine;

public class MoneyScript : MonoBehaviour
{
    private TextMeshProUGUI text; 

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }
    
    public void MoneyUpdate(int value)
    {
        text.text = "$ " + value;
    }
}
