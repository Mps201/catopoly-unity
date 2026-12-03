using System;
using System.Collections.Generic;
using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public class InventoryData
    {
        private readonly List<ResourceData> _items = new();

        public IReadOnlyList<ResourceData> Items => _items;

        public event Action<ResourceData> OnItemAdded;

        public bool AddItem(ResourceData item)
        {
            _items.Add(item);
            OnItemAdded?.Invoke(item);
            return true;
        }
    }
}