using UnityEngine;
using Catopoly.Data;

namespace Catopoly.Components
{
    public class BoxComponent : MonoBehaviour
    {
        private InventoryData _data;
        private Vector2Int _cell;

        public InventoryData Data => _data;

        private void Start()
        {
            _cell = GridManager.Instance.WorldToCell(transform.position);
            _data = new InventoryData();

            GridManager.Instance.RegisterBox(_cell, this);
        }

        private void OnDestroy()
        {
            if (_data != null)
            {
                GridManager.Instance?.UnregisterBox(_cell);
            }
        }

        public bool TryAcceptResource(ResourceData resource)
        {
            return _data.AddItem(resource);
        }
    }
}