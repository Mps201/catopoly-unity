using System;
using System.Collections.Generic;
using UnityEngine;
using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public class ConveyorData
    {
        public Vector2Int Position { get; }
        public Direction Direction { get; }
        public int MaxCapacity { get; } = 5;

        private readonly Queue<ResourceData> _resources = new();

        public IEnumerable<ResourceData> Resources => _resources;
        public bool IsFull => _resources.Count >= MaxCapacity;
        public bool IsEmpty => _resources.Count == 0;

        public event Action<ConveyorData, ResourceData> OnResourceAdded;
        public event Action<ConveyorData, ResourceData> OnResourceRemoved;

        public ConveyorData(Vector2Int position, Direction direction)
        {
            Position = position;
            Direction = direction;
        }

        public bool TryAddResource(ResourceData resource)
        {
            if (IsFull)
                return false;

            _resources.Enqueue(resource);
            OnResourceAdded?.Invoke(this, resource);
            return true;
        }

        public ResourceData PeekResource()
        {
            return IsEmpty ? null : _resources.Peek();
        }

        public ResourceData TryRemoveResource()
        {
            if (IsEmpty)
                return null;

            ResourceData resource = _resources.Dequeue();
            OnResourceRemoved?.Invoke(this, resource);
            return resource;
        }

        public ResourceData TryRemoveResource(ResourceType type)
        {
            if (IsEmpty)
                return null;

            ResourceData[] resources = _resources.ToArray();
            foreach (var resource in resources)
            {
                if (resource.Type == type)
                {
                    _resources.Clear();
                    foreach (var r in resources)
                    {
                        if (r != resource)
                            _resources.Enqueue(r);
                    }

                    OnResourceRemoved?.Invoke(this, resource);
                    return resource;
                }
            }

            return null;
        }
    }
}