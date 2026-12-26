using UnityEngine;
using UnityEngine.UI;

public abstract class Item : MonoBehaviour
{
    public enum itemCategory { none = -1, potion, weapon, shield }

    [Header("Item Category")]
    [SerializeField] itemCategory itemType = itemCategory.none;

    [Header("Item Image/Object")]
    [SerializeField] public string itemName;
    [SerializeField] public Image itemImage;
    [SerializeField] public GameObject itemObject;

    [Header("Items stats")]
    [SerializeField] public float healAmount = 0f;
    [SerializeField] public float damageAmount = 0f;
    [SerializeField] public float defendAmount = 0f;

    [SerializeField] public int maxCapacityAmount = 1;

    public virtual void UseItem()
    {

    }


}
