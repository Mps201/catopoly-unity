using UnityEngine;
using Catopoly.Data;

namespace Catopoly.Components
{
    public class MachineComponent : MonoBehaviour
    {
        private MachineData _data;
        private Vector2Int _cell;

        public MachineData Data => _data;

        private void Start()
        {
            _cell = GridManager.Instance.WorldToCell(transform.position);
            _data = new MachineData(_cell);

            GridManager.Instance.RegisterMachine(_cell, this);
        }

        private void OnDestroy()
        {
            if (_data != null)
            {
                GridManager.Instance?.UnregisterMachine(_cell);
            }
        }

        public bool TryAcceptResource(ResourceData resource)
        {
            return _data.TryAcceptResource(resource);
        }

        public ResourceData TryTakeResource()
        {
            return _data.TryTakeResource();
        }
    }
}