using System.Collections.Generic;
using UnityEngine;

public class Inventory<TEnum> where TEnum : System.Enum
{

    public Dictionary<TEnum, int> items;

    public Inventory()
    {
        items = new Dictionary<TEnum, int>();

        foreach (TEnum item in System.Enum.GetValues(typeof(TEnum)))
        {
            items[item] = 0;
        }
    }

    public Inventory(Dictionary<TEnum, int> initialItems)
    {
        items = new Dictionary<TEnum, int>();

        foreach (TEnum item in System.Enum.GetValues(typeof(TEnum)))
        {
            if (initialItems.ContainsKey(item))
            {
                items[item] = initialItems[item];
            }
            else
            {
                items[item] = 0;
            }
        }
    }

    /// <summary>
    /// Adds an item to the inventory. If the item already exists, it increases the quantity by 1; otherwise, it adds the item with a quantity of 1.
    /// </summary>
    /// <param name="item"></param>
    public void AddItem(TEnum item)
    {
        if (items.ContainsKey(item))
        {
            items[item]++;
        }
        else
        {
            items[item] = 1;
        }
    }

    /// <summary>
    /// Adds the specified quantity of an item to the inventory. If the item already exists, it increases the quantity; otherwise, it adds the item with the specified quantity.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="quantity"></param>
    public void AddItem(TEnum item, int quantity)
    {
        if (items.ContainsKey(item))
        {
            items[item] += quantity;
        }
        else
        {
            items[item] = quantity;
        }
    }

    public void RemoveItem(TEnum item)
    {
        if (items.ContainsKey(item))
        {
            items[item]--;
            if (items[item] < 0)
            {
                items[item] = 0;
            }
        }
    }

    /// <summary>
    /// Removes the specified quantity of an item from the inventory. If the item exists, it decreases the quantity; if the quantity becomes less than 0, it sets it to 0. If the item does not exist, it does nothing.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="quantity"></param>
    public void RemoveItem(TEnum item, int quantity)
    {
        if (items.ContainsKey(item))
        {
            items[item] -= quantity;
            if (items[item] < 0)
            {
                items[item] = 0;
            }
        }
    }

    /// <summary>
    /// Gets the quantity of the specified item in the inventory.
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    public int GetItemQ(TEnum item)
    {
        if (items.ContainsKey(item))
        {
            return items[item];
        }
        return 0;
    }

    /// <summary>
    /// Gets a list of all items in the inventory that have a quantity greater than 0.
    /// </summary>
    /// <returns></returns>
    public List<TEnum> GetAllItems()
    {
        List<TEnum> itemList = new List<TEnum>();
        foreach (var item in items)
        {
            if (item.Value > 0)
            {
                itemList.Add(item.Key);
            }
        }
        return itemList;
    }
}
