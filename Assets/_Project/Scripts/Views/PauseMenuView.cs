using System;
using Catopoly.Controllers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Catopoly.Views
{
    /// <summary>
    /// Представление меню паузы: связывает клики кнопок с событиями
    /// интерфейса, показывает/скрывает панель и управляет Time.timeScale.
    /// Игровой логики не содержит.
    /// </summary>
    public class PauseMenuView : MonoBehaviour, IPauseMenuView
    {
        [Header("Кнопка открытия")]
        [SerializeField] private Button openButton;

        [Header("Панель паузы")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Button resumeButton;
        [SerializeField] private TMP_Text resumeText;
        [SerializeField] private Button languageButton;
        [SerializeField] private TMP_Text languageText;

        /// <inheritdoc />
        public event Action OnOpenClicked;

        /// <inheritdoc />
        public event Action OnResumeClicked;

        /// <inheritdoc />
        public event Action OnLanguageToggleClicked;

        private void Awake()
        {
            if (openButton != null)
            {
                openButton.onClick.AddListener(() => OnOpenClicked?.Invoke());
            }

            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(() => OnResumeClicked?.Invoke());
            }

            if (languageButton != null)
            {
                languageButton.onClick.AddListener(() => OnLanguageToggleClicked?.Invoke());
            }
        }

        private void OnDestroy()
        {
            if (openButton != null)
            {
                openButton.onClick.RemoveAllListeners();
            }

            if (resumeButton != null)
            {
                resumeButton.onClick.RemoveAllListeners();
            }

            if (languageButton != null)
            {
                languageButton.onClick.RemoveAllListeners();
            }
        }

        /// <inheritdoc />
        public void Show()
        {
            if (pausePanel != null)
            {
                pausePanel.SetActive(true);
            }

            Time.timeScale = 0f;
        }

        /// <inheritdoc />
        public void Hide()
        {
            if (pausePanel != null)
            {
                pausePanel.SetActive(false);
            }

            Time.timeScale = 1f;
        }

        /// <inheritdoc />
        public void SetTitle(string text)
        {
            if (titleText != null)
            {
                titleText.text = text;
            }
        }

        /// <inheritdoc />
        public void SetResumeText(string text)
        {
            if (resumeText != null)
            {
                resumeText.text = text;
            }
        }

        /// <inheritdoc />
        public void SetLanguageText(string text)
        {
            if (languageText != null)
            {
                languageText.text = text;
            }
        }
    }
}