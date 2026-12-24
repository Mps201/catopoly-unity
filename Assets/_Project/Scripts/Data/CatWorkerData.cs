using System;
using UnityEngine;
using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public class CatWorkerData
    {
        public CatSpecialization Specialization { get; set; } = CatSpecialization.GeneralWorker;
        public CatAction Action { get; set; } = CatAction.GroomSelf;
        public ResourceType ProductToProduce { get; set; } = ResourceType.Wool;
        public ResourceType InputResource { get; set; } = ResourceType.None;
        public Vector2Int? SourceCell { get; set; }
        public Vector2Int? DestinationCell { get; set; }
        public ResourceData CurrentResource { get; set; }
        public CatWorkerState State { get; set; } = CatWorkerState.Idle;
        public float ProductionTimer { get; set; }
        public float ProductionProgress { get; set; }
        public bool UsesMachine { get; set; } = false;
        public CatStats Stats { get; } = new CatStats();

        public event Action<CatWorkerState> OnStateChanged;
        public event Action<ResourceData> OnResourcePicked;
        public event Action<ResourceData> OnResourceDropped;
        public event Action<float> OnProductionProgressChanged;
        public event Action<ResourceType> OnResourceProduced;
        public void RaiseResourceProduced(ResourceType type) => OnResourceProduced?.Invoke(type);

        public float GetProductionTime()
        {
            float baseTime = 0f;
            switch (ProductToProduce)
            {
                case ResourceType.Wool: baseTime = 6f; break;
                case ResourceType.Fabric: baseTime = 10f; break;
                case ResourceType.Scarf:
                case ResourceType.Gloves: baseTime = 16f; break;
            }

            if (UsesMachine)
                baseTime /= 2f;

            return baseTime / Stats.ProductionSpeed;
        }

        public void SetState(CatWorkerState newState)
        {
            if (State == newState) return;
            State = newState;
            OnStateChanged?.Invoke(newState);
        }

        public void SetProgress(float progress)
        {
            ProductionProgress = Mathf.Clamp01(progress);
            OnProductionProgressChanged?.Invoke(ProductionProgress);
        }

        public void ResetProduction()
        {
            ProductionTimer = 0f;
            ProductionProgress = 0f;
        }

        public void RaiseResourcePicked(ResourceData resource)
        {
            OnResourcePicked?.Invoke(resource);
        }

        public void RaiseResourceDropped(ResourceData resource)
        {
            OnResourceDropped?.Invoke(resource);
        }

        public void SetProduct(ResourceType product)
        {
            ProductToProduce = product;
            InputResource = CatRecipes.GetInputFor(product);
        }
    }
}