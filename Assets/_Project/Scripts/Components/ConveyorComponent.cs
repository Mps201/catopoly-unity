using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;

namespace Catopoly.Components
{
    [RequireComponent(typeof(ConveyorRenderer))]
    public class ConveyorComponent : MonoBehaviour
    {
        [SerializeField] private Direction direction = Direction.Right;
        [SerializeField] private float transferCooldown = 0.5f;

        private ConveyorData _data;
        private float _lastTransferTime;

        public ConveyorData Data => _data;
        public Direction Direction
        {
            get => direction;
            set => direction = value;
        }

        private void Start()
        {
            Vector2Int cell = GridManager.Instance.WorldToCell(transform.position);

            _data = new ConveyorData(cell, direction);
            _lastTransferTime = 0f;

            GridManager.Instance.RegisterConveyor(cell, this);

            ConveyorRenderer renderer = GetComponent<ConveyorRenderer>();
            renderer?.Initialize(_data);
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

            if (Time.time - _lastTransferTime < transferCooldown)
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
                _lastTransferTime = Time.time;
                return;
            }

            MachineComponent machine = GridManager.Instance.GetMachineAt(nextCell);
            if (machine != null && machine.TryAcceptResource(resource))
            {
                _data.TryRemoveResource();
                _lastTransferTime = Time.time;
                return;
            }

            BoxComponent box = GridManager.Instance.GetBoxAt(nextCell);
            if (box != null && box.TryAcceptResource(resource))
            {
                _data.TryRemoveResource();
                _lastTransferTime = Time.time;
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