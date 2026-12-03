using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;

namespace Catopoly.Components
{
    [RequireComponent(typeof(ConveyorRenderer))]
    public class ConveyorComponent : MonoBehaviour
    {
        [SerializeField] private Direction direction = Direction.Right;

        private ConveyorData _data;

        public ConveyorData Data => _data;

        private void Awake()
        {
            Vector2Int cell = GridManager.Instance.WorldToCell(transform.position);

            _data = new ConveyorData(cell, direction);

            GridManager.Instance.RegisterConveyor(cell, this);

            ConveyorRenderer renderer = GetComponent<ConveyorRenderer>();
            renderer?.Initialize(_data);

            // ВРЕМЕННО: добавляем тестовый ресурс
            _data.TryAddResource(new ResourceData(ResourceType.Wool));
        }

        private void OnDestroy()
        {
            if (_data != null)
            {
                GridManager.Instance?.UnregisterConveyor(_data.Position);
            }
        }

        private void Update()
        {
            if (_data == null || _data.IsEmpty)
                return;

            TryTransferResource();
        }

        private void TryTransferResource()
        {
            ResourceData resource = _data.PeekResource();
            if (resource == null)
                return;

            Vector2Int nextCell = GetNextCell();

            ConveyorComponent nextConveyor = GridManager.Instance.GetConveyorAt(nextCell);
            if (nextConveyor != null && nextConveyor.Data.TryAddResource(resource))
            {
                _data.TryRemoveResource();
                return;
            }

            MachineComponent machine = GridManager.Instance.GetMachineAt(nextCell);
            if (machine != null && machine.TryAcceptResource(resource))
            {
                _data.TryRemoveResource();
                return;
            }

            BoxComponent box = GridManager.Instance.GetBoxAt(nextCell);
            if (box != null && box.TryAcceptResource(resource))
            {
                _data.TryRemoveResource();
            }
        }

        private Vector2Int GetNextCell()
        {
            Vector2Int next = _data.Position;
            switch (_data.Direction)
            {
                case Direction.Up: next.y += 1; break;
                case Direction.Down: next.y -= 1; break;
                case Direction.Left: next.x -= 1; break;
                case Direction.Right: next.x += 1; break;
            }
            return next;
        }
    }
}