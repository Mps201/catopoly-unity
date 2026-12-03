using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;

namespace Catopoly.Components
{
    public class MachineComponent : MonoBehaviour
    {
        [SerializeField] private ResourceType inputResource = ResourceType.Wool;
        [SerializeField] private ResourceType outputResource = ResourceType.Fabric;
        [SerializeField] private float productionTime = 5f;

        private MachineData _data;

        public MachineData Data => _data;

        private void Awake()
        {
            Vector2Int cell = GridManager.Instance.WorldToCell(transform.position);
            RecipeData recipe = new RecipeData(inputResource, outputResource, productionTime);
            _data = new MachineData(cell, recipe);

            GridManager.Instance.RegisterMachine(cell, this);
        }

        private void OnDestroy()
        {
            if (_data != null)
            {
                GridManager.Instance?.UnregisterMachine(_data.Position);
            }
        }

        public bool TryAcceptResource(ResourceData resource)
        {
            if (resource.Type != _data.Recipe.Input)
                return false;

            _data.StartProduction();
            return true;
        }

        private void Update()
        {
            _data?.UpdateProduction(Time.deltaTime);
        }
    }
}