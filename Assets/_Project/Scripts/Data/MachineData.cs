using System;
using UnityEngine;

namespace Catopoly.Data
{
    public class MachineData
    {
        public Vector2Int Position { get; }
        public ResourceData StoredResource { get; private set; }
        public bool IsOccupied => StoredResource != null;

        public event Action<MachineData, ResourceData> OnResourceStored;
        public event Action<MachineData, ResourceData> OnResourceTaken;

        public MachineData(Vector2Int position)
        {
            Position = position;
        }

        public bool TryAcceptResource(ResourceData resource)
        {
            if (IsOccupied)
                return false;

            StoredResource = resource;
            OnResourceStored?.Invoke(this, resource);
            return true;
        }

        public ResourceData TryTakeResource()
        {
            if (!IsOccupied)
                return null;

            ResourceData resource = StoredResource;
            StoredResource = null;
            OnResourceTaken?.Invoke(this, resource);
            return resource;
        }
    }
}