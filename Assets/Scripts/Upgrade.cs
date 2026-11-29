using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Upgrade : MonoBehaviour
{
    [SerializeField] private int price; 
    [SerializeField] private GameObject[] OpenLinks;

    [SerializeField] private TextMeshProUGUI PriceText;
    
    public int Price => price;
    private void Awake()
    {
        foreach(var link in OpenLinks)
        {
            link.SetActive(false);
        }
        PriceText.text = "Цена покупки $ "+ price;
    }
}
