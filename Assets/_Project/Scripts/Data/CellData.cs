using System;
using UnityEngine;
using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public class CellData
    {
        public Vector2Int Coordinates { get; }
        public CellType Type { get; private set; }
        public Direction? ConveyorDirection { get; private set; }
        public bool IsOccupied => Type != CellType.Empty;

        public event Action<CellData> OnChanged;

        public CellData(Vector2Int coordinates)
        {
            Coordinates = coordinates;
            Type = CellType.Empty;
            ConveyorDirection = null;
        }

        public void SetConveyor(Direction direction)
        {
            Type = CellType.Conveyor;
            ConveyorDirection = direction;
            NotifyChanged();
        }

        public void SetMachine()
        {
            Type = CellType.Machine;
            ConveyorDirection = null;
            NotifyChanged();
        }

        public void SetBox()
        {
            Type = CellType.Box;
            ConveyorDirection = null;
            NotifyChanged();
        }

        public void Clear()
        {
            Type = CellType.Empty;
            ConveyorDirection = null;
            NotifyChanged();
        }

        private void NotifyChanged()
        {
            OnChanged?.Invoke(this);
        }
    }
}