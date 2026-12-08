using UnityEngine;

public enum UpgradeType
{
    Document,      // documentsPerQuota
    QuotaTime,     // quotaTime
    PlayerJump,    // m_jumpForce
    Box,           // телепорт бокса
    ShelfsMax,     // maxObjects
    ShelfSpeed     // SetGlobalSpeed
}

public enum ModifyOperation
{
    Add,      
    Subtract,  
    Set,       
}

[CreateAssetMenu(fileName = "UpgradeInfo", menuName = "Upgrades/UpgradeInfo")]
public class UpgradeInfo : ScriptableObject
{
    [Header("UI")]
    public string upgradeName;
    [TextArea] public string description;

    [Header("Cost")]
    public int price = 5;

    [Header("Effect")]
    public UpgradeType type;
    public ModifyOperation operation = ModifyOperation.Add;
    public float value;           
}