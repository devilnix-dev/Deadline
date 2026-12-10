using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    [SerializeField] private UpgradeInfo upgradeInfo;
    [SerializeField] private TextMeshProUGUI nameText;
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
}