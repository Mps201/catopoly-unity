using System;
using UnityEngine;
using Catopoly.Data.Enums;

namespace Catopoly.Data
{
    public class MachineData
    {
        public Vector2Int Position { get; }
        public RecipeData Recipe { get; private set; }
        public bool IsWorking { get; private set; }
        public float Progress { get; private set; }

        public event Action<MachineData> OnStateChanged;
        public event Action<MachineData, ResourceData> OnProductReady;

        public MachineData(Vector2Int position, RecipeData recipe)
        {
            Position = position;
            Recipe = recipe;
        }

        public void StartProduction()
        {
            if (IsWorking)
                return;

            IsWorking = true;
            Progress = 0f;
            OnStateChanged?.Invoke(this);
        }

        public void UpdateProduction(float deltaTime)
        {
            if (!IsWorking)
                return;

            Progress += deltaTime;

            if (Progress >= Recipe.ProductionTime)
            {
                CompleteProduction();
            }
        }

        private void CompleteProduction()
        {
            IsWorking = false;
            Progress = 0f;
            ResourceData product = new ResourceData(Recipe.Output);
            OnProductReady?.Invoke(this, product);
            OnStateChanged?.Invoke(this);
        }

        public void SetRecipe(RecipeData recipe)
        {
            Recipe = recipe;
        }
    }
}