using System.Data.Common;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;

public class ItemDropped : MonoBehaviour
{
    public ItemInstance itemBeing;
    //public float pickupRange = 3f; // fallback in case you want custom per-item range
    public SpriteRenderer sr;
    public bool disableUpdateIcon;
    public bool isPickable;
    public bool isMoney;
    //public bool allowMerging;

    private bool isMerging;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        UpdateItemOverlay();
    }

    public void UpdateItemOverlay()
    {
        // if(itemBeing.data.itemName == "Money")
        // {
        // sr.sprite = itemBeing.data.icon;
        // }else if(itemBeing.data.itemName == "More Money")
        // {
        // sr.sprite = itemBeing.data.icon;
        // }
        if (sr != null && itemBeing != null && !disableUpdateIcon)
            sr.sprite = itemBeing.data.icon;
    }

    void Update()
    {
        //CheckMouseHover();
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        ItemDropped iD = col.transform.GetComponent<ItemDropped>();
        if (iD == null || !isMoney || !iD.isMoney)
            return;

        if (isMerging || iD.isMerging)
            return;

        if (itemBeing == null || iD.itemBeing == null)
            return;

        if (!ShouldHandleMerge(iD))
            return;

        if ((itemBeing.data.itemName == "Money" || itemBeing.data.itemName == "More Money")
            && (iD.itemBeing.data.itemName == "Money" || iD.itemBeing.data.itemName == "More Money")
            && itemBeing.amount >= iD.itemBeing.amount)
        {
            isMerging = true;
            iD.isMerging = true;

            print("merged!");
            int oldAmount = itemBeing.amount + iD.itemBeing.amount;
            Destroy(col.gameObject);
            if (itemBeing.data.itemName != "More Money")
            {
                itemBeing.data = GameData.premadeItems[1].data;
            }
            itemBeing.amount = oldAmount;
            //GameObject newSpawned = GameData.InstantiateBetter(GameData.premadeItems[1],transform.position);
            UpdateItemOverlay();
        }
    }

    private bool ShouldHandleMerge(ItemDropped other)
    {
        return GetInstanceID() > other.GetInstanceID();
    }
}
