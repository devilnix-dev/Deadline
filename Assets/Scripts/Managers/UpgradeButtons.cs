using TMPro;
using UnityEngine;

public class UpgradeButtons : Singleton<UpgradeButtons>
{
    [SerializeField] private UpgradeInfo[] upgrades;
    
    [SerializeField] private TextMeshProUGUI Description;
    [SerializeField] private TextMeshProUGUI Price;
    
    public void UpdateDecription(UpgradeInfo upgradeInfo)
    {
        foreach(UpgradeInfo upd in upgrades)
        {
            if(upd.type == upgradeInfo.type)
            {
                Description.text = upd.description;
                Price.text = $"Цена покупки: {upd.price}";
            }
        }
    }
}
