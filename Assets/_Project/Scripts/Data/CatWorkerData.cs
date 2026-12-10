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
        public CatStats Stats { get; } = new CatStats();

        public event Action<CatWorkerState> OnStateChanged;
        public event Action<ResourceData> OnResourcePicked;
        public event Action<ResourceData> OnResourceDropped;
        public event Action<float> OnProductionProgressChanged;

        public float GetProductionTime()
        {
            float baseTime = 0f;
            switch (ProductToProduce)
            {
                case ResourceType.Wool: baseTime = 3f; break;
                case ResourceType.Fabric: baseTime = 5f; break;
                case ResourceType.Scarf:
                case ResourceType.Gloves: baseTime = 8f; break;
            }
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
    }
}