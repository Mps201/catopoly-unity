using UnityEngine;
using UnityEngine.UI;
using Catopoly.Components;
using Catopoly.Data;
using Catopoly.Data.Enums;

namespace Catopoly.UI
{
    public class CatInfoPanel : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI nameLabel;
        [SerializeField] private TMPro.TextMeshProUGUI stateLabel;
        [SerializeField] private TMPro.TextMeshProUGUI satietyLabel;
        [SerializeField] private TMPro.TextMeshProUGUI moodLabel;
        [SerializeField] private TMPro.TextMeshProUGUI woolTimerLabel;
        [SerializeField] private Button feedButton;
        [SerializeField] private Button petButton;

        private CatMovement _catMovement;
        private CatData _data;
        private float _woolProductionTime = 10f;

        private void Start()
        {
            _catMovement = FindObjectOfType<CatMovement>();
            if (_catMovement == null)
            {
                Debug.LogWarning("[CatInfoPanel] CatMovement не найден в сцене");
                return;
            }

            _woolProductionTime = _catMovement.WoolProductionTime;
            Initialize(_catMovement.Data);

            if (feedButton != null)
                feedButton.onClick.AddListener(() => _catMovement.Feed());
            if (petButton != null)
                petButton.onClick.AddListener(() => _catMovement.Pet());
        }

        public void Initialize(CatData data)
        {
            _data = data;
            _data.OnSatietyChanged += OnSatietyChanged;
            _data.OnMoodChanged += OnMoodChanged;
            _data.OnWoolTimerChanged += OnWoolTimerChanged;
            _data.OnStateChanged += OnStateChanged;
            UpdateAll();
        }

        private void OnDestroy()
        {
            if (_data != null)
            {
                _data.OnSatietyChanged -= OnSatietyChanged;
                _data.OnMoodChanged -= OnMoodChanged;
                _data.OnWoolTimerChanged -= OnWoolTimerChanged;
                _data.OnStateChanged -= OnStateChanged;
            }
        }

        private void UpdateAll()
        {
            if (_data == null) return;

            if (nameLabel != null) nameLabel.text = _data.Name;
            UpdateState(_data.State);
            OnSatietyChanged(_data.Satiety);
            OnMoodChanged(_data.Mood);
            OnWoolTimerChanged(_data.WoolTimer);
        }

        private void OnSatietyChanged(float value)
        {
            if (satietyLabel != null) satietyLabel.text = $"Сытость: {Mathf.CeilToInt(value)}";
        }

        private void OnMoodChanged(float value)
        {
            if (moodLabel != null) moodLabel.text = $"Настроение: {Mathf.CeilToInt(value)}";
        }

        private void OnWoolTimerChanged(float value)
        {
            if (woolTimerLabel != null)
            {
                float remaining = Mathf.Max(0f, _woolProductionTime - value);
                woolTimerLabel.text = $"Шерсть через: {Mathf.CeilToInt(remaining)}с";
            }
        }

        private void OnStateChanged(CatState state)
        {
            UpdateState(state);
        }

        private void UpdateState(CatState state)
        {
            if (stateLabel == null) return;

            stateLabel.text = state switch
            {
                CatState.Idle => "Отдыхает",
                CatState.Walking => "Идёт",
                CatState.Working => "Работает",
                CatState.Hungry => "Голоден!",
                CatState.Sleeping => "Спит",
                _ => state.ToString()
            };
        }
    }
}