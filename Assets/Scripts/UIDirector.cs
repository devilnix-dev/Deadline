using TMPro;
using UnityEngine;

public class UIDirector : MonoBehaviour
{
    [SerializeField] private GameObject Triggers;
    [SerializeField] private TextMeshProUGUI Money;
    [SerializeField] private TextMeshProUGUI Quotas;

    private TriggerDirector triggerDirector;
    private void Awake()
    {
        triggerDirector = Triggers.GetComponent<TriggerDirector>();
    }

    
    public void MoneyChange(int value)
    {
        Money.text = $"Документов {value} из {triggerDirector.DocumentsPerQuota}";
    }
    public void QuotaChange(int value)
    {
        Quotas.text = $"День {value} из {triggerDirector.QuotasMax}";
    }
}
