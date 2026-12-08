using System.Linq;
using UnityEngine;

public class UpgradeManager : Singleton<UpgradeManager>
{
    [SerializeField] UpgradeInfo[] upgrades;

    public int Money{
        get {return money;}
        set
        {
            money = value;
        }
    }
    private int money;
    private bool TrySpendMoney(int price)
    {
        if (Money - price < 0)
        {
            return false;
        }
        Money -= price;
        return true;
    }

    public void TryApplyUpgrade(int type)//!!!что-то сделать с магическим числом 
    {
        var upgrade = upgrades.FirstOrDefault(x => (int)x.type == type);
        if (upgrade == null) return;
        if (TrySpendMoney(upgrade.price))
        {
            switch (upgrade.type)
            {
                case UpgradeType.ShelfSpeed:         
                    break;
                case UpgradeType.Box:
                    break;
                case UpgradeType.Document:
                    break;
                case UpgradeType.PlayerJump:
                    break;
                case UpgradeType.QuotaTime:
                    break;
                case UpgradeType.ShelfsMax:
                    break;
            }
        }
    }
}
