using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;
using Catopoly.Components;

namespace Catopoly.Logic
{
    public class CatWorkLogic
    {
        private readonly CatWorkerData _data;

        public CatWorkLogic(CatWorkerData data)
        {
            _data = data;
        }

        public void Update(float deltaTime)
        {
            switch (_data.State)
            {
                case CatWorkerState.Idle:
                    HandleIdle();
                    break;

                case CatWorkerState.GoingToSource:
                    break;

                case CatWorkerState.Working:
                    HandleWorking(deltaTime);
                    break;

                case CatWorkerState.GoingToDestination:
                    break;
            }
        }

        private void HandleIdle()
        {
            if (_data.Action == CatAction.None)
                return;

            if (_data.Action == CatAction.GroomSelf)
            {
                _data.ResetProduction();
                _data.SetState(CatWorkerState.Working);
                return;
            }

            if (_data.ProductToProduce == ResourceType.None)
                return;
            if (!_data.SourceCell.HasValue || !_data.DestinationCell.HasValue)
                return;

            if (HasResourceAtSource())
                _data.SetState(CatWorkerState.GoingToSource);
        }

        private bool HasResourceAtSource()
        {
            ConveyorComponent conveyor = GridManager.Instance.GetConveyorAt(_data.SourceCell.Value);
            if (conveyor != null && !conveyor.Data.IsEmpty)
            {
                foreach (var resource in conveyor.Data.Resources)
                {
                    if (resource.Type == _data.InputResource)
                        return true;
                }
            }

            MachineComponent machine = GridManager.Instance.GetMachineAt(_data.SourceCell.Value);
            if (machine != null && machine.Data.IsOccupied)
            {
                ResourceData stored = machine.Data.StoredResource;
                if (stored != null && stored.Type == _data.InputResource)
                    return true;
            }

            return false;
        }

        private void HandleWorking(float deltaTime)
        {
            _data.ProductionTimer += deltaTime;
            float totalTime = _data.GetProductionTime();
            _data.SetProgress(_data.ProductionTimer / totalTime);

            if (_data.ProductionTimer >= totalTime)
            {
                CompleteProduction();
            }
        }

        private void CompleteProduction()
        {
            _data.CurrentResource = new ResourceData(_data.ProductToProduce);
            _data.RaiseResourceProduced(_data.ProductToProduce); 
            _data.ResetProduction();
            _data.SetState(CatWorkerState.GoingToDestination);
        }

        public bool TryPickResource()
        {
            if (!_data.SourceCell.HasValue) return false;
            if (_data.Action == CatAction.GroomSelf) return false;
            if (_data.InputResource == ResourceType.None) return false;

            ConveyorComponent conveyor = GridManager.Instance.GetConveyorAt(_data.SourceCell.Value);
            if (conveyor != null && !conveyor.Data.IsEmpty)
            {
                ResourceData r = conveyor.Data.TryRemoveResource(_data.InputResource);
                if (r != null)
                {
                    _data.CurrentResource = r;
                    _data.RaiseResourcePicked(r);
                    return true;
                }
            }

            MachineComponent machine = GridManager.Instance.GetMachineAt(_data.SourceCell.Value);
            if (machine != null)
            {
                ResourceData r = machine.Data.StoredResource;
                // ← КЛЮЧ: проверяем тип, иначе станок отдаёт что попало
                if (r != null && r.Type == _data.InputResource)
                {
                    machine.TryTakeResource();
                    _data.CurrentResource = r;
                    _data.RaiseResourcePicked(r);
                    return true;
                }
            }

            return false;
        }

        public bool TryDropResource()
        {
            if (_data.CurrentResource == null || !_data.DestinationCell.HasValue)
                return false;

            ConveyorComponent destination = GridManager.Instance.GetConveyorAt(_data.DestinationCell.Value);
            if (destination != null && destination.Data.TryAddResource(_data.CurrentResource))
            {
                _data.RaiseResourceDropped(_data.CurrentResource);
                _data.CurrentResource = null;
                return true;
            }

            BoxComponent box = GridManager.Instance.GetBoxAt(_data.DestinationCell.Value);
            if (box != null && box.TryAcceptResource(_data.CurrentResource))
            {
                _data.RaiseResourceDropped(_data.CurrentResource);
                _data.CurrentResource = null;
                return true;
            }

            return false;
        }

        public Vector3? GetTargetPosition()
        {
            switch (_data.State)
            {
                case CatWorkerState.GoingToSource:
                    if (_data.SourceCell.HasValue)
                        return GridManager.Instance.CellToWorld(_data.SourceCell.Value);
                    break;

                case CatWorkerState.GoingToDestination:
                    if (_data.DestinationCell.HasValue)
                        return GridManager.Instance.CellToWorld(_data.DestinationCell.Value);
                    break;
            }

            return null;
        }
    }
}