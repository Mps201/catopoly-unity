using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;
using Catopoly.Components;

namespace Catopoly.Components
{
    public class GridVisualizer : MonoBehaviour
    {
        [SerializeField] private GridManager gridManager;
        [SerializeField] private Color emptyCellColor = new Color(1f, 1f, 1f, 0.1f);
        [SerializeField] private Color conveyorColor = Color.blue;
        [SerializeField] private Color machineColor = Color.red;
        [SerializeField] private Color boxColor = Color.green;
        [SerializeField] private Color hoverColor = Color.yellow;

        private Vector2Int? _hoveredCell;

        private void Update()
        {
            UpdateHoveredCell();
        }

        private void UpdateHoveredCell()
        {
            _hoveredCell = null;

            if (gridManager == null || gridManager.CurrentBuildMode == BuildMode.None)
                return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("Floor")))
            {
                int x = Mathf.FloorToInt(hit.point.x);
                int z = Mathf.FloorToInt(hit.point.z);
                _hoveredCell = new Vector2Int(x, z);
            }
        }

        private void OnDrawGizmos()
        {
            if (gridManager == null || gridManager.GridData == null)
                return;

            if (gridManager.CurrentBuildMode == BuildMode.None)
                return;

            GridData grid = gridManager.GridData;

            for (int x = 0; x < grid.Width; x++)
            {
                for (int z = 0; z < grid.Height; z++)
                {
                    CellData cell = grid.GetCell(x, z);
                    Color cellColor = GetCellColor(cell);

                    Vector3 cellCenter = new Vector3(x + 0.5f, 0.01f, z + 0.5f);
                    Gizmos.color = cellColor;
                    Gizmos.DrawWireCube(cellCenter, new Vector3(1f, 0.01f, 1f));
                }
            }

            if (_hoveredCell.HasValue && grid.IsValidPosition(_hoveredCell.Value))
            {
                Vector3 hoverCenter = new Vector3(_hoveredCell.Value.x + 0.5f, 0.02f, _hoveredCell.Value.y + 0.5f);
                Gizmos.color = hoverColor;
                Gizmos.DrawWireCube(hoverCenter, new Vector3(1f, 0.02f, 1f));
            }
        }

        private Color GetCellColor(CellData cell)
        {
            if (cell == null)
                return emptyCellColor;

            switch (cell.Type)
            {
                case CellType.Conveyor:
                    return conveyorColor;
                case CellType.Machine:
                    MachineComponent machine = GridManager.Instance.GetMachineAt(cell.Coordinates);
                    if (machine != null && machine.Data.IsOccupied)
                        return new Color(1f, 0.5f, 0f);
                    return machineColor;
                case CellType.Box:
                    return boxColor;
                default:
                    return emptyCellColor;
            }
        }
    }
}