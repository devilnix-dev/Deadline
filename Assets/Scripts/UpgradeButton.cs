using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour,
    IPointerEnterHandler
{
    [SerializeField] private UpgradeInfo upgradeInfo;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI price;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        nameText.text = upgradeInfo.upgradeName;
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (UpgradeManager.Instance.TryApplyUpgrade(upgradeInfo))
            button.interactable = false;
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        descriptionText.text = upgradeInfo.description;
        price.text = $"Цена покупки: {upgradeInfo.price}";
    }
}