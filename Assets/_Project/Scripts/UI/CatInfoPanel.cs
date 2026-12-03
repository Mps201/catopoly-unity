using UnityEngine;
using UnityEngine.UIElements;
using Catopoly.Data;

namespace Catopoly.UI
{
    public class CatInfoPanel : MonoBehaviour
    {
        private UIDocument _uiDocument;
        private Label _nameLabel;
        private Label _stateLabel;

        private CatData _data;

        public void Initialize(CatData data)
        {
            _data = data;
            SetupUI();
        }

        private void SetupUI() { }

        private void Update()
        {
            if (_data == null) return;

            UpdateUI();
        }

        private void UpdateUI() { }
    }
}