using UnityEngine;
using Catopoly.Data;
using Catopoly.Data.Enums;

namespace Catopoly.Components
{
    public class ResourceService : MonoBehaviour
    {
        public static ResourceService Instance { get; private set; }

        public ResourceManager Manager { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Manager = new ResourceManager();
        }
    }
}