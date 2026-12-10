using UnityEngine;

[CreateAssetMenu(fileName = "QuotaInfo", menuName = "Quotas/QuotaInfo")]
public class QuotaInfo : ScriptableObject
{
    public int MaxQuotas = 5;
    [Tooltip("Изначально документов на квоту")]
    public int documentsPerQuota = 5;
    [Tooltip("Прибавка к документам на следующую квоту")]
    public int documentsIncrease = 3;
    [Header("Remaining quota time")]
    public float Time = 180f;
}
