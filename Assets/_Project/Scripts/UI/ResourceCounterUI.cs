using UnityEngine;
using Catopoly.Components;
using Catopoly.Data;
using Catopoly.Data.Enums;

namespace Catopoly.UI
{
    public class ResourceCounterUI : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI woolText;
        [SerializeField] private TMPro.TextMeshProUGUI fabricText;
        [SerializeField] private TMPro.TextMeshProUGUI scarfText;
        [SerializeField] private TMPro.TextMeshProUGUI glovesText;

        private ResourceManager Manager => ResourceService.Instance?.Manager;

        private void Start()
        {
            if (Manager != null)
            {
                Manager.OnCountChanged += OnCountChanged;
                UpdateAll();
            }
        }

        private void OnDestroy()
        {
            if (Manager != null)
                Manager.OnCountChanged -= OnCountChanged;
        }

        private void OnCountChanged(ResourceType type, int count)
        {
            UpdateLine(type, count);
        }

        private void UpdateAll()
        {
            UpdateLine(ResourceType.Wool, Manager.GetCount(ResourceType.Wool));
            UpdateLine(ResourceType.Fabric, Manager.GetCount(ResourceType.Fabric));
            UpdateLine(ResourceType.Scarf, Manager.GetCount(ResourceType.Scarf));
            UpdateLine(ResourceType.Gloves, Manager.GetCount(ResourceType.Gloves));
        }

        private void UpdateLine(ResourceType type, int count)
        {
            switch (type)
            {
                case ResourceType.Wool:
                    if (woolText != null) woolText.text = $"Шерсть: {count}";
                    break;
                case ResourceType.Fabric:
                    if (fabricText != null) fabricText.text = $"Ткань: {count}";
                    break;
                case ResourceType.Scarf:
                    if (scarfText != null) scarfText.text = $"Шарфик: {count}";
                    break;
                case ResourceType.Gloves:
                    if (glovesText != null) glovesText.text = $"Перчатки: {count}";
                    break;
            }
        }
    }
}