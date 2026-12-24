using System;
using Catopoly.Controllers;
using Catopoly.Data.Enums;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Catopoly.Views
{
    /// <summary>
    /// Представление панели инструментов строительства: связывает клики
    /// кнопок с событиями интерфейса и подсвечивает активный режим.
    /// Игровой логики не содержит.
    /// </summary>
    public class BuildToolbarView : MonoBehaviour, IBuildToolbarView
    {
        [Header("Кнопки режимов строительства")]
        [SerializeField] private Button conveyorButton;
        [SerializeField] private Button machineButton;
        [SerializeField] private Button boxButton;
        [SerializeField] private Button removeButton;
        [SerializeField] private Button cancelButton;

        [Header("Подписи кнопок")]
        [SerializeField] private TMP_Text conveyorText;
        [SerializeField] private TMP_Text machineText;
        [SerializeField] private TMP_Text boxText;
        [SerializeField] private TMP_Text removeText;
        [SerializeField] private TMP_Text cancelText;

        [Header("Цвета подсветки")]
        [SerializeField] private Color normalColor = new Color(54f / 255f, 57f / 255f, 63f / 255f);
        [SerializeField] private Color activeColor = Color.yellow;

        /// <inheritdoc />
        public event Action<BuildMode> OnBuildButtonClicked;

        private Image _conveyorImage;
        private Image _machineImage;
        private Image _boxImage;
        private Image _removeImage;
        private Image _cancelImage;

        private void Awake()
        {
            _conveyorImage = conveyorButton != null ? conveyorButton.GetComponent<Image>() : null;
            _machineImage = machineButton != null ? machineButton.GetComponent<Image>() : null;
            _boxImage = boxButton != null ? boxButton.GetComponent<Image>() : null;
            _removeImage = removeButton != null ? removeButton.GetComponent<Image>() : null;
            _cancelImage = cancelButton != null ? cancelButton.GetComponent<Image>() : null;

            if (conveyorButton != null)
            {
                conveyorButton.onClick.AddListener(() => OnBuildButtonClicked?.Invoke(BuildMode.PlaceConveyor));
            }

            if (machineButton != null)
            {
                machineButton.onClick.AddListener(() => OnBuildButtonClicked?.Invoke(BuildMode.PlaceMachine));
            }

            if (boxButton != null)
            {
                boxButton.onClick.AddListener(() => OnBuildButtonClicked?.Invoke(BuildMode.PlaceBox));
            }

            if (removeButton != null)
            {
                removeButton.onClick.AddListener(() => OnBuildButtonClicked?.Invoke(BuildMode.Remove));
            }

            if (cancelButton != null)
            {
                cancelButton.onClick.AddListener(() => OnBuildButtonClicked?.Invoke(BuildMode.None));
            }

            // Все кнопки сразу красятся в тёмный normalColor.
            SetActiveMode(BuildMode.None);
        }

        private void OnDestroy()
        {
            if (conveyorButton != null)
            {
                conveyorButton.onClick.RemoveAllListeners();
            }

            if (machineButton != null)
            {
                machineButton.onClick.RemoveAllListeners();
            }

            if (boxButton != null)
            {
                boxButton.onClick.RemoveAllListeners();
            }

            if (removeButton != null)
            {
                removeButton.onClick.RemoveAllListeners();
            }

            if (cancelButton != null)
            {
                cancelButton.onClick.RemoveAllListeners();
            }
        }

        /// <inheritdoc />
        public void SetActiveMode(BuildMode mode)
        {
            SetButtonColor(_conveyorImage, mode == BuildMode.PlaceConveyor);
            SetButtonColor(_machineImage, mode == BuildMode.PlaceMachine);
            SetButtonColor(_boxImage, mode == BuildMode.PlaceBox);
            SetButtonColor(_removeImage, mode == BuildMode.Remove);
        }

        /// <inheritdoc />
        public void SetButtonText(BuildMode mode, string text)
        {
            switch (mode)
            {
                case BuildMode.PlaceConveyor:
                    if (conveyorText != null)
                    {
                        conveyorText.text = text;
                    }

                    break;
                case BuildMode.PlaceMachine:
                    if (machineText != null)
                    {
                        machineText.text = text;
                    }

                    break;
                case BuildMode.PlaceBox:
                    if (boxText != null)
                    {
                        boxText.text = text;
                    }

                    break;
                case BuildMode.Remove:
                    if (removeText != null)
                    {
                        removeText.text = text;
                    }

                    break;
                default:
                    if (cancelText != null)
                    {
                        cancelText.text = text;
                    }

                    break;
            }
        }

        private void SetButtonColor(Image image, bool active)
        {
            if (image != null)
            {
                image.color = active ? activeColor : normalColor;
            }
        }
    }
}