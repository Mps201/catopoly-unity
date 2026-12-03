using System;
using UnityEngine;
using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public class GridData
    {
        public int Width { get; }
        public int Height { get; }
        
        private readonly CellData[,] _cells;

        public event Action<CellData> OnCellChanged;

        public GridData(int width, int height)
        {
            Width = width;
            Height = height;
            _cells = new CellData[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int z = 0; z < height; z++)
                {
                    _cells[x, z] = new CellData(new Vector2Int(x, z));
                    _cells[x, z].OnChanged += NotifyCellChanged;
                }
            }
        }

        public CellData GetCell(int x, int z)
        {
            if (x < 0 || x >= Width || z < 0 || z >= Height)
                return null;
            return _cells[x, z];
        }

        public CellData GetCell(Vector2Int coordinates)
        {
            return GetCell(coordinates.x, coordinates.y);
        }

        public bool IsValidPosition(Vector2Int coordinates)
        {
            return coordinates.x >= 0 && coordinates.x < Width &&
                   coordinates.y >= 0 && coordinates.y < Height;
        }

        public bool CanPlace(Vector2Int coordinates, CellType type)
        {
            CellData cell = GetCell(coordinates);
            if (cell == null)
                return false;

            if (type == CellType.Empty)
                return cell.IsOccupied;

            return !cell.IsOccupied;
        }

        public void PlaceConveyor(Vector2Int coordinates, Direction direction)
        {
            if (!CanPlace(coordinates, CellType.Conveyor))
                return;

            GetCell(coordinates).SetConveyor(direction);
        }

        public void PlaceMachine(Vector2Int coordinates)
        {
            if (!CanPlace(coordinates, CellType.Machine))
                return;

            GetCell(coordinates).SetMachine();
        }

        public void PlaceBox(Vector2Int coordinates)
        {
            if (!CanPlace(coordinates, CellType.Box))
                return;

            GetCell(coordinates).SetBox();
        }

        public void RemoveObject(Vector2Int coordinates)
        {
            CellData cell = GetCell(coordinates);
            if (cell != null && cell.IsOccupied)
            {
                cell.Clear();
            }
        }

        private void NotifyCellChanged(CellData cell)
        {
            OnCellChanged?.Invoke(cell);
        }
    }
}