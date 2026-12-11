using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class UpgradeManager : Singleton<UpgradeManager>
{
    [SerializeField] private UpgradeInfo[] upgrades;
    [SerializeField] private Transform BoxCords;
    [SerializeField] private GameObject Box;
    private readonly HashSet<UpgradeInfo> purchased = new();
    public bool IsPurchased(UpgradeInfo info) => purchased.Contains(info);
    private bool TrySpendMoney(int price)
    {
        if (GameManager.Instance.Money - price < 0)
        {
            return false;
        }
        GameManager.Instance.Money -= price;
        return true;
    }

    public bool TryApplyUpgrade(UpgradeInfo upgradeInfo)
    {
        var upgrade = upgrades.FirstOrDefault(x => x == upgradeInfo);
        if (upgrade == null) return false;
        if (purchased.Contains(upgradeInfo)) return false;
        if (TrySpendMoney(upgrade.price))
        {
            purchased.Add(upgradeInfo);
            switch (upgrade.type)
            {
                case UpgradeType.ShelfSpeed:         
                    GlobalAnimatorSpeedManager.Instance.SetGlobalSpeed(upgrade.value);
                    break;
                case UpgradeType.Box:
                    Box.transform.position = BoxCords.position;
                    break;
                case UpgradeType.Document:
                    QuotaManager.Instance.documentsPerQuota -= (int)upgrade.value;
                    break;
                case UpgradeType.PlayerJump:
                    Controller3D.Instance.m_jumpForce = upgrade.value;
                    break;
                case UpgradeType.QuotaTime:
                    QuotaManager.Instance.QuotaTime += upgrade.value;
                    break;
                case UpgradeType.ShelfsMax:
                    InteractionManager.Instance.maxObjects = (int)upgrade.value;
                    break;
            }
        }
        else
        {
            return false;
        }
        return true;
    }
}
