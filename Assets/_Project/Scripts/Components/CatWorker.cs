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
        [SerializeField] private CatAction action = CatAction.GroomSelf;

        [Header("Ресурсы")]
        [SerializeField] private ResourceType inputResource = ResourceType.None;
        [SerializeField] private ResourceType productToProduce = ResourceType.Wool;

        [Header("Источник (откуда брать ресурс)")]
        [SerializeField] private ConveyorComponent sourceConveyor = null;
        [SerializeField] private MachineComponent sourceMachine = null;

        [Header("Назначение (куда класть ресурс)")]
        [SerializeField] private ConveyorComponent destinationConveyor = null;
        [SerializeField] private BoxComponent destinationBox = null;

        private CatWorkerData _data;
        private CatWorkLogic _logic;
        private CatMovement _movement;

        public CatWorkerData Data => _data;

        public event Action<CatWorker> OnCatSelected;

        private void Start()
        {
            _data = new CatWorkerData
            {
                Specialization = specialization,
                Action = action,
                InputResource = inputResource,
                ProductToProduce = productToProduce
            };

            if (sourceConveyor != null)
            {
                _data.SourceCell = GridManager.Instance.WorldToCell(sourceConveyor.transform.position);
            }
            else if (sourceMachine != null)
            {
                _data.SourceCell = GridManager.Instance.WorldToCell(sourceMachine.transform.position);
            }
            _data.UsesMachine = sourceMachine != null;

            if (destinationConveyor != null)
            {
                _data.DestinationCell = GridManager.Instance.WorldToCell(destinationConveyor.transform.position);
            }
            else if (destinationBox != null)
            {
                _data.DestinationCell = GridManager.Instance.WorldToCell(destinationBox.transform.position);
            }

            _logic = new CatWorkLogic(_data);
            _movement = GetComponent<CatMovement>();

            _data.OnStateChanged += OnStateChanged;
        }

        private void OnDestroy()
        {
            _data.OnStateChanged -= OnStateChanged;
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

        public void SetInputResource(ResourceType resource)
        {
            _data.InputResource = resource;
        }

        public void SetProduct(ResourceType product)
        {
            _data.ProductToProduce = product;
        }

        public void SetSource(Vector2Int? cell)
        {
            _data.SourceCell = cell;
        }

        public void SetDestination(Vector2Int? cell)
        {
            _data.DestinationCell = cell;
        }

        public void SetSourceConveyor(ConveyorComponent conveyor)
        {
            sourceConveyor = conveyor;
            sourceMachine = null;
            _data.SourceCell = conveyor != null
                ? GridManager.Instance.WorldToCell(conveyor.transform.position)
                : (Vector2Int?)null;
            _data.UsesMachine = false;
        }

        public void SetSourceMachine(MachineComponent machine)
        {
            sourceMachine = machine;
            sourceConveyor = null;
            _data.SourceCell = machine != null
                ? GridManager.Instance.WorldToCell(machine.transform.position)
                : (Vector2Int?)null;
            _data.UsesMachine = machine != null;
        }

        public void SetDestinationConveyor(ConveyorComponent conveyor)
        {
            destinationConveyor = conveyor;
            destinationBox = null;
            _data.DestinationCell = conveyor != null
                ? GridManager.Instance.WorldToCell(conveyor.transform.position)
                : (Vector2Int?)null;
        }

        public void SetDestinationBox(BoxComponent box)
        {
            destinationBox = box;
            destinationConveyor = null;
            _data.DestinationCell = box != null
                ? GridManager.Instance.WorldToCell(box.transform.position)
                : (Vector2Int?)null;
        }
    }
}