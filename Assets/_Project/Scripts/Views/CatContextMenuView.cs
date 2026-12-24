using System;
using Catopoly.Controllers;
using Catopoly.Data.Enums;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Catopoly.Views
{
    /// <summary>
    /// Представление контекстного меню кота: связывает клики кнопок
    /// с событиями интерфейса и управляет видимостью панелей.
    /// Игровой логики не содержит.
    /// </summary>
    public class CatContextMenuView : MonoBehaviour, ICatContextMenuView
    {
        [Header("Корень меню")]
        [SerializeField] private GameObject rootPanel;
        [SerializeField] private TMP_Text catNameText;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private TMP_Text productText;
        [SerializeField] private TMP_Text pickHintText;

        [Header("Основные кнопки")]
        [SerializeField] private Button groomButton;
        [SerializeField] private Button produceButton;
        [SerializeField] private Button workButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private TMP_Text groomText;
        [SerializeField] private TMP_Text produceText;
        [SerializeField] private TMP_Text workText;
        [SerializeField] private TMP_Text closeText;

        [Header("Список выбора ресурса")]
        [SerializeField] private GameObject resourcePickerPanel;
        [SerializeField] private Button woolButton;
        [SerializeField] private Button fabricButton;
        [SerializeField] private Button scarfButton;
        [SerializeField] private Button glovesButton;
        [SerializeField] private TMP_Text woolText;
        [SerializeField] private TMP_Text fabricText;
        [SerializeField] private TMP_Text scarfText;
        [SerializeField] private TMP_Text glovesText;

        [Header("Панель выбора маршрута")]
        [SerializeField] private GameObject routePickerPanel;
        [SerializeField] private Button sourceButton;
        [SerializeField] private Button destinationButton;
        [SerializeField] private TMP_Text sourceText;
        [SerializeField] private TMP_Text destinationText;

        /// <inheritdoc />
        public event Action OnGroomClicked;

        /// <inheritdoc />
        public event Action OnProduceClicked;

        /// <inheritdoc />
        public event Action OnWorkClicked;

        /// <inheritdoc />
        public event Action<ResourceType> OnResourceSelected;

        /// <inheritdoc />
        public event Action OnPickSourceClicked;

        /// <inheritdoc />
        public event Action OnPickDestinationClicked;

        /// <inheritdoc />
        public event Action OnCloseClicked;

        private void Awake()
        {
            if (groomButton != null)
            {
                groomButton.onClick.AddListener(() => OnGroomClicked?.Invoke());
            }

            if (produceButton != null)
            {
                produceButton.onClick.AddListener(() => OnProduceClicked?.Invoke());
            }

            if (workButton != null)
            {
                workButton.onClick.AddListener(() => OnWorkClicked?.Invoke());
            }

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(() => OnCloseClicked?.Invoke());
            }

            if (woolButton != null)
            {
                woolButton.onClick.AddListener(() => OnResourceSelected?.Invoke(ResourceType.Wool));
            }

            if (fabricButton != null)
            {
                fabricButton.onClick.AddListener(() => OnResourceSelected?.Invoke(ResourceType.Fabric));
            }

            if (scarfButton != null)
            {
                scarfButton.onClick.AddListener(() => OnResourceSelected?.Invoke(ResourceType.Scarf));
            }

            if (glovesButton != null)
            {
                glovesButton.onClick.AddListener(() => OnResourceSelected?.Invoke(ResourceType.Gloves));
            }

            if (sourceButton != null)
            {
                sourceButton.onClick.AddListener(() => OnPickSourceClicked?.Invoke());
            }

            if (destinationButton != null)
            {
                destinationButton.onClick.AddListener(() => OnPickDestinationClicked?.Invoke());
            }
        }

        private void OnDestroy()
        {
            if (groomButton != null)
            {
                groomButton.onClick.RemoveAllListeners();
            }

            if (produceButton != null)
            {
                produceButton.onClick.RemoveAllListeners();
            }

            if (workButton != null)
            {
                workButton.onClick.RemoveAllListeners();
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
            }

            if (woolButton != null)
            {
                woolButton.onClick.RemoveAllListeners();
            }

            if (fabricButton != null)
            {
                fabricButton.onClick.RemoveAllListeners();
            }

            if (scarfButton != null)
            {
                scarfButton.onClick.RemoveAllListeners();
            }

            if (glovesButton != null)
            {
                glovesButton.onClick.RemoveAllListeners();
            }

            if (sourceButton != null)
            {
                sourceButton.onClick.RemoveAllListeners();
            }

            if (destinationButton != null)
            {
                destinationButton.onClick.RemoveAllListeners();
            }
        }

        /// <inheritdoc />
        public void Show(string catName)
        {
            if (catNameText != null)
            {
                catNameText.text = catName;
            }

            if (rootPanel != null)
            {
                rootPanel.SetActive(true);
            }
        }

        /// <inheritdoc />
        public void Hide()
        {
            if (rootPanel != null)
            {
                rootPanel.SetActive(false);
            }
        }

        /// <inheritdoc />
        public void SetStatusText(string text)
        {
            if (statusText != null)
            {
                statusText.text = text;
            }
        }

        /// <inheritdoc />
        public void SetProductText(string text)
        {
            if (productText != null)
            {
                productText.text = text;
            }
        }

        /// <inheritdoc />
        public void SetPickHint(string hint)
        {
            if (pickHintText != null)
            {
                pickHintText.text = hint;
            }
        }

        /// <inheritdoc />
        public void ShowResourcePicker(bool visible)
        {
            if (resourcePickerPanel != null)
            {
                resourcePickerPanel.SetActive(visible);
            }
        }

        /// <inheritdoc />
        public void ShowRoutePicker(bool visible)
        {
            if (routePickerPanel != null)
            {
                routePickerPanel.SetActive(visible);
            }
        }

        /// <inheritdoc />
        public void SetStaticLabels(string groom, string produce, string work,
            string pickSource, string pickDest, string close,
            string wool, string fabric, string scarf, string gloves)
        {
            if (groomText != null)
            {
                groomText.text = groom;
            }

            if (produceText != null)
            {
                produceText.text = produce;
            }

            if (workText != null)
            {
                workText.text = work;
            }

            if (sourceText != null)
            {
                sourceText.text = pickSource;
            }

            if (destinationText != null)
            {
                destinationText.text = pickDest;
            }

            if (closeText != null)
            {
                closeText.text = close;
            }

            if (woolText != null)
            {
                woolText.text = wool;
            }

            if (fabricText != null)
            {
                fabricText.text = fabric;
            }

            if (scarfText != null)
            {
                scarfText.text = scarf;
            }

            if (glovesText != null)
            {
                glovesText.text = gloves;
            }
        }
    }
}