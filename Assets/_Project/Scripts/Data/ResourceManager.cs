using System;
using System.Collections.Generic;
using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public class ResourceManager
    {
        private readonly Dictionary<ResourceType, int> _counts = new();

        public event Action<ResourceType, int> OnCountChanged;

        public int GetCount(ResourceType type)
        {
            return _counts.TryGetValue(type, out int count) ? count : 0;
        }

        public void Add(ResourceType type, int amount)
        {
            if (type == ResourceType.None || amount <= 0)
                return;

            int newCount = GetCount(type) + amount;
            _counts[type] = newCount;
            OnCountChanged?.Invoke(type, newCount);
        }

        public bool Remove(ResourceType type, int amount)
        {
            if (amount <= 0 || GetCount(type) < amount)
                return false;

            int newCount = GetCount(type) - amount;
            _counts[type] = newCount;
            OnCountChanged?.Invoke(type, newCount);
            return true;
        }

        public IReadOnlyDictionary<ResourceType, int> GetAll() => _counts;
    }
}