using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public class ResourceData
    {
        public ResourceType Type { get; }
        public int Count { get; private set; }

        public ResourceData(ResourceType type, int count = 1)
        {
            Type = type;
            Count = count;
        }

        public void Add(int amount)
        {
            Count += amount;
        }

        public bool Remove(int amount)
        {
            if (Count < amount)
                return false;

            Count -= amount;
            return true;
        }
    }
}