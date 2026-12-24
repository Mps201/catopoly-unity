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
            if (_data.Action == CatAction.GroomSelf)
            {
                _data.ResetProduction();
                _data.SetState(CatWorkerState.Working);
            }
            else if (_data.SourceCell.HasValue)
            {
                _data.SetState(CatWorkerState.GoingToSource);
            }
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
            _data.ResetProduction();
            _data.SetState(CatWorkerState.GoingToDestination);
        }

        public bool TryPickResource()
        {
            if (!_data.SourceCell.HasValue)
                return false;

            if (_data.Action == CatAction.GroomSelf)
                return false;

            ConveyorComponent sourceConveyor = GridManager.Instance.GetConveyorAt(_data.SourceCell.Value);
            if (sourceConveyor != null && !sourceConveyor.Data.IsEmpty)
            {
                ResourceData resource = sourceConveyor.Data.TryRemoveResource(_data.InputResource);
                if (resource != null)
                {
                    _data.CurrentResource = resource;
                    _data.RaiseResourcePicked(resource);
                    return true;
                }
            }

            MachineComponent sourceMachine = GridManager.Instance.GetMachineAt(_data.SourceCell.Value);
            if (sourceMachine != null)
            {
                ResourceData resource = sourceMachine.TryTakeResource();
                if (resource != null)
                {
                    _data.CurrentResource = resource;
                    _data.RaiseResourcePicked(resource);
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