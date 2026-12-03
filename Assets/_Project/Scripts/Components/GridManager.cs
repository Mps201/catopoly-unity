using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;
using System;

namespace Catopoly.Components
{
    public class GridManager : MonoBehaviour
    {
        [SerializeField] private int gridWidth = 30;
        [SerializeField] private int gridHeight = 30;
        [SerializeField] private LayerMask floorLayer;

        private GridData _gridData;
        private BuildMode _currentBuildMode;

        public GridData GridData => _gridData;
        public BuildMode CurrentBuildMode => _currentBuildMode;

        public event Action<BuildMode> OnBuildModeChanged;

        private void Awake()
        {
            _gridData = new GridData(gridWidth, gridHeight);
            _currentBuildMode = BuildMode.None;
        }

        private void Update()
        {
            if (_currentBuildMode == BuildMode.None)
                return;

            if (!Input.GetMouseButtonDown(0))
                return;

            HandleClick();
        }

        private void HandleClick()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, floorLayer))
                return;

            Vector2Int cellCoordinates = WorldToCell(hit.point);

            if (!_gridData.IsValidPosition(cellCoordinates))
                return;

            ExecuteBuildAction(cellCoordinates);
        }

        private void ExecuteBuildAction(Vector2Int coordinates)
        {
            switch (_currentBuildMode)
            {
                case BuildMode.PlaceConveyor:
                    _gridData.PlaceConveyor(coordinates, Direction.Right);
                    break;

                case BuildMode.PlaceMachine:
                    _gridData.PlaceMachine(coordinates);
                    break;

                case BuildMode.PlaceBox:
                    _gridData.PlaceBox(coordinates);
                    break;

                case BuildMode.Remove:
                    _gridData.RemoveObject(coordinates);
                    break;
            }
        }

        public void SetBuildMode(BuildMode mode)
        {
            _currentBuildMode = mode;
            OnBuildModeChanged?.Invoke(mode);
        }

        private Vector2Int WorldToCell(Vector3 worldPosition)
        {
            int x = Mathf.FloorToInt(worldPosition.x);
            int z = Mathf.FloorToInt(worldPosition.z);
            return new Vector2Int(x, z);
        }
    }
}