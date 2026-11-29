#region

using System;
using System.Collections.Generic;
using System.Linq;
using Rects;

#endregion

public class Inventory
{
    private readonly ReactList<Item> _allStoredItems;

    public int CurrentSize => _allStoredItems.Value.Sum(item => item.Count);

    public int MaxSize { get; }

    public IReadOnlyList<IReadonlyItem> AllItems => _allStoredItems.Value;

    public Inventory(List<Item> allStoredItems, int maxSize)
    {
        _allStoredItems = new ReactList<Item>(allStoredItems);
        MaxSize = maxSize;
    }

    public bool TryAdd(Item addingItem)
    {
        if (CurrentSize + addingItem.Count >= MaxSize)
            return false;

        _allStoredItems.Add(addingItem);

        return true;
    }

    public bool TryGetItemsBy(string name, int count, out List<Item> foundItems)
    {
        foundItems = new List<Item>();
        int foundCount = 0;

        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        if (string.IsNullOrEmpty(name))
            throw new ArgumentNullException(nameof(name));

        for (int i = 0; i < count; i++)
        {
            Item item = _allStoredItems.Value.First(item => item.Name == name);
            foundItems.Add(item);
            foundCount += item.Count;

            if (foundCount <= count)
                _allStoredItems.Remove(item);
            else
                item.SetCount(foundCount - count);

            if (foundCount >= count)
                break;
        }

        return foundCount >= count;
    }
}

public class Item : IReadonlyItem, IEquatable<Item>
{
    public string Name { get; }
    public int Count { get; private set; }

    public Item(string name, int count)
    {
        Name = name;
        Count = count;
    }

    public void SetCount(int newCount)
    {
        Count = newCount;
    }

    public bool Equals(Item other)
    {
        if (other == null)
            return false;

        return Name == other.Name;
    }
}

public interface IReadonlyItem
{
    public string Name { get; }
    public int Count { get; }
}