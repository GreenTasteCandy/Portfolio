using UnityEngine;

public enum ItemType { None = 0, Order, Draw, Supply, Mage, Extra }
public class ItemManager : MonoBehaviour
{

}

[System.Serializable]
public class Item
{
    public string name;
    public string docs;
    public ItemType type;
    public string checker;

    public int[] value = new int[5];
}
