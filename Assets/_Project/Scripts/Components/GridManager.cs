using System;
using System.Collections.Generic;
using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;

namespace Catopoly.Components
{
    public class GridManager : MonoBehaviour
    {
        public static GridManager Instance { get; private set; }

        [SerializeField] private int gridWidth = 30;
        [SerializeField] private int gridHeight = 30;
        [SerializeField] private LayerMask floorLayer;
        [SerializeField] private GameObject conveyorPrefab;
        [SerializeField] private GameObject machinePrefab;
        [SerializeField] private GameObject boxPrefab;

        private GridData _gridData;
        private BuildMode _currentBuildMode;

        private readonly Dictionary<Vector2Int, ConveyorComponent> _conveyors = new();
        private readonly Dictionary<Vector2Int, MachineComponent> _machines = new();
        private readonly Dictionary<Vector2Int, BoxComponent> _boxes = new();

        public GridData GridData => _gridData;
        public BuildMode CurrentBuildMode => _currentBuildMode;

        public event Action<BuildMode> OnBuildModeChanged;

        public IReadOnlyDictionary<Vector2Int, ConveyorComponent> Conveyors => _conveyors;
        public IReadOnlyDictionary<Vector2Int, MachineComponent> Machines => _machines;
        public IReadOnlyDictionary<Vector2Int, BoxComponent> Boxes => _boxes;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _gridData = new GridData(gridWidth, gridHeight);
            _currentBuildMode = BuildMode.None;
        }

        private void Update()
        {
            if (_currentBuildMode == BuildMode.None)
                return;

            if (!Input.GetMouseButtonDown(0))
                return;

            if (UnityEngine.EventSystems.EventSystem.current != null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) return;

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
                    if (IsCellOccupied(coordinates)) return;
                    _gridData.PlaceConveyor(coordinates, Direction.Right);
                    SpawnPrefab(conveyorPrefab, coordinates);
                    break;

                case BuildMode.PlaceMachine:
                    if (IsCellOccupied(coordinates)) return;
                    _gridData.PlaceMachine(coordinates);
                    SpawnPrefab(machinePrefab, coordinates);
                    break;

                case BuildMode.PlaceBox:
                    if (IsCellOccupied(coordinates)) return;
                    _gridData.PlaceBox(coordinates);
                    SpawnPrefab(boxPrefab, coordinates);
                    break;

                case BuildMode.Remove:
                    if (!IsCellOccupied(coordinates)) return;
                    RemoveObjectAt(coordinates);
                    _gridData.RemoveObject(coordinates);
                    break;
            }
        }

        private bool IsCellOccupied(Vector2Int cell)
        {
            return _conveyors.ContainsKey(cell)
                || _machines.ContainsKey(cell)
                || _boxes.ContainsKey(cell);
        }

        private void SpawnPrefab(GameObject prefab, Vector2Int coordinates)
        {
            if (prefab == null)
                return;

            Vector3 worldPos = CellToWorld(coordinates);
            Instantiate(prefab, worldPos, Quaternion.identity);
        }

        private void RemoveObjectAt(Vector2Int coordinates)
        {
            if (_conveyors.TryGetValue(coordinates, out ConveyorComponent conveyor))
            {
                _conveyors.Remove(coordinates);
                Destroy(conveyor.gameObject);
            }
            else if (_machines.TryGetValue(coordinates, out MachineComponent machine))
            {
                _machines.Remove(coordinates);
                Destroy(machine.gameObject);
            }
            else if (_boxes.TryGetValue(coordinates, out BoxComponent box))
            {
                _boxes.Remove(coordinates);
                Destroy(box.gameObject);
            }
        }

        internal void RegisterConveyor(Vector2Int cell, ConveyorComponent conveyor)
            => _conveyors[cell] = conveyor;

        internal void UnregisterConveyor(Vector2Int cell)
            => _conveyors.Remove(cell);

        internal void RegisterMachine(Vector2Int cell, MachineComponent machine)
            => _machines[cell] = machine;

        internal void UnregisterMachine(Vector2Int cell)
            => _machines.Remove(cell);

        internal void RegisterBox(Vector2Int cell, BoxComponent box)
            => _boxes[cell] = box;

        internal void UnregisterBox(Vector2Int cell)
            => _boxes.Remove(cell);

        public ConveyorComponent GetConveyorAt(Vector2Int cell)
            => _conveyors.TryGetValue(cell, out var c) ? c : null;

        public MachineComponent GetMachineAt(Vector2Int cell)
            => _machines.TryGetValue(cell, out var m) ? m : null;

        public BoxComponent GetBoxAt(Vector2Int cell)
            => _boxes.TryGetValue(cell, out var b) ? b : null;

        public void SetBuildMode(BuildMode mode)
        {
            _currentBuildMode = mode;
            OnBuildModeChanged?.Invoke(mode);
        }

        public Vector2Int WorldToCell(Vector3 worldPosition)
        {
            int x = Mathf.FloorToInt(worldPosition.x);
            int z = Mathf.FloorToInt(worldPosition.z);
            return new Vector2Int(x, z);
        }

        public Vector3 CellToWorld(Vector2Int cell)
        {
            return new Vector3(cell.x + 0.5f, 0f, cell.y + 0.5f);
        }

        public void ClearAll()
        {
            foreach (var c in _conveyors.Values) Destroy(c.gameObject);
            foreach (var m in _machines.Values) Destroy(m.gameObject);
            foreach (var b in _boxes.Values) Destroy(b.gameObject);
            _conveyors.Clear();
            _machines.Clear();
            _boxes.Clear();
            _gridData = new GridData(gridWidth, gridHeight);
        }

        public ConveyorComponent SpawnConveyor(Vector2Int cell, Direction dir)
        {
            if (conveyorPrefab == null) return null;
            var go = Instantiate(conveyorPrefab, CellToWorld(cell), Quaternion.identity);
            var comp = go.GetComponent<ConveyorComponent>();
            if (comp != null) comp.Direction = dir;
            return comp;
        }

        public MachineComponent SpawnMachine(Vector2Int cell)
        {
            if (machinePrefab == null) return null;
            return Instantiate(machinePrefab, CellToWorld(cell), Quaternion.identity).GetComponent<MachineComponent>();
        }

        public BoxComponent SpawnBox(Vector2Int cell)
        {
            if (boxPrefab == null) return null;
            return Instantiate(boxPrefab, CellToWorld(cell), Quaternion.identity).GetComponent<BoxComponent>();
        }
    }
}