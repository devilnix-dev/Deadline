using TMPro;
using UnityEngine;

public class DescriptionUpdate : Singleton<DescriptionUpdate>
{
    [SerializeField] private UpgradeInfo[] upgrades;
    
    [SerializeField] private TextMeshProUGUI Description;
    [SerializeField] private TextMeshProUGUI Price;
    
    public void UpdateDescription(UpgradeInfo upgradeInfo)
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
