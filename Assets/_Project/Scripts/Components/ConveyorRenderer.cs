using UnityEngine;
using Catopoly.Data;

namespace Catopoly.Components
{
    public class ConveyorRenderer : MonoBehaviour
    {
        [SerializeField] private GameObject resourcePrefab;
        [SerializeField] private Transform resourceContainer;

        private ConveyorData _data;

        public void Initialize(ConveyorData data)
        {
            _data = data;
            _data.OnResourceAdded += OnResourceAdded;
            _data.OnResourceRemoved += OnResourceRemoved;
        }

        private void OnDestroy()
        {
            if (_data != null)
            {
                _data.OnResourceAdded -= OnResourceAdded;
                _data.OnResourceRemoved -= OnResourceRemoved;
            }
        }

        private void OnResourceAdded(ConveyorData conveyor, ResourceData resource)
        {
            SpawnResourceVisual(resource);
        }

        private void OnResourceRemoved(ConveyorData conveyor, ResourceData resource)
        {
            RemoveOldestResourceVisual();
        }

        private void SpawnResourceVisual(ResourceData resource)
        {
            if (resourcePrefab == null || resourceContainer == null)
                return;

            GameObject visual = Instantiate(resourcePrefab, resourceContainer);
        }

        private void RemoveOldestResourceVisual()
        {
            if (resourceContainer == null || resourceContainer.childCount == 0)
                return;

            Destroy(resourceContainer.GetChild(0).gameObject);
        }
    }
}