using UnityEngine;
public enum ItemID
{
    Left,
    Middle ,
    Right
}

public class ShelfItem : MonoBehaviour
{
    [SerializeField] private ItemID itemID;
    public ItemID ItemID
    {
        get => itemID;
    }

}
