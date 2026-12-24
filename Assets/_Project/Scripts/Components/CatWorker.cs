using System;
using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;
using Catopoly.Logic;

namespace Catopoly.Components
{
    [RequireComponent(typeof(CatMovement))]
    [RequireComponent(typeof(CatSelection))]
    public class CatWorker : MonoBehaviour
    {
        [Header("Специализация и действие")]
        [SerializeField] private CatSpecialization specialization = CatSpecialization.GeneralWorker;
        [SerializeField] private CatAction action = CatAction.None;

        private CatWorkerData _data;
        private CatWorkLogic _logic;
        private CatMovement _movement;

        public CatWorkerData Data => _data;
        public string CatName => _movement != null && _movement.Data != null
            ? _movement.Data.Name
            : gameObject.name;

        public int CatId => _movement != null && _movement.Data != null ? _movement.Data.Id : -1;
        
        public event Action<CatWorker> OnCatSelected;

        private void Start()
        {
            _data = new CatWorkerData
            {
                Specialization = specialization,
                Action = CatAction.None
            };

            _logic = new CatWorkLogic(_data);
            _movement = GetComponent<CatMovement>();

            _data.OnStateChanged += OnStateChanged;
            _data.OnResourceProduced += OnResourceProduced;
            _data.OnResourcePicked += OnResourcePicked;
        }

        private void OnDestroy()
        {
            _data.OnStateChanged -= OnStateChanged;
            _data.OnResourceProduced -= OnResourceProduced;
            _data.OnResourcePicked -= OnResourcePicked;
        }

        private void Update()
        {
            _logic.Update(Time.deltaTime);

            Vector3? target = _logic.GetTargetPosition();
            if (target.HasValue)
            {
                _movement.SetTarget(target.Value);

                if (_movement.HasArrived(target.Value))
                {
                    OnArrivedAtTarget();
                }
            }
            else
            {
                _movement.ClearTarget();
            }
        }

        private void OnArrivedAtTarget()
        {
            switch (_data.State)
            {
                case CatWorkerState.GoingToSource:
                    if (_logic.TryPickResource())
                    {
                        _data.ResetProduction();
                        _data.SetState(CatWorkerState.Working);
                    }
                    else
                    {
                        _data.SetState(CatWorkerState.Idle);
                    }
                    break;

                case CatWorkerState.GoingToDestination:
                    if (_logic.TryDropResource())
                    {
                        _data.SetState(CatWorkerState.Idle);
                    }
                    else
                    {
                        _data.SetState(CatWorkerState.Idle);
                    }
                    break;
            }
        }

        private void OnStateChanged(CatWorkerState newState)
        {
            // Для UI Артёма — событие подписано
        }

        public void Select()
        {
            OnCatSelected?.Invoke(this);
        }

        public void SetSpecialization(CatSpecialization spec)
        {
            _data.Specialization = spec;
        }

        public void SetAction(CatAction action)
        {
            _data.Action = action;
        }

        public void SetInputResource(ResourceType input)
        {
            _data.InputResource = input;
        }

        public void SetProduct(ResourceType product)
        {
            _data.ProductToProduce = product;
            _data.InputResource = CatRecipes.GetInputFor(product);
        }

        public void SetSource(Vector2Int? cell)
        {
            _data.SourceCell = cell;
            _data.UsesMachine = cell.HasValue
                && GridManager.Instance.GetMachineAt(cell.Value) != null;
        }

        public void SetDestination(Vector2Int? cell)
        {
            _data.DestinationCell = cell;
        }

        private void OnResourceProduced(ResourceType type)
        {
            var manager = ResourceService.Instance?.Manager;
            if (manager != null)
                manager.Add(type, 1);
        }

        private void OnResourcePicked(ResourceData resource)
        {
            var manager = ResourceService.Instance?.Manager;
            if (manager != null)
                manager.Remove(resource.Type, 1);
        }

        public void ResetToIdle()
        {
            _movement?.ResetToStart();
            if (_data == null) return;
            _data.CurrentResource = null;
            _data.ResetProduction();
            _data.SetState(CatWorkerState.Idle);
        }
    }
}