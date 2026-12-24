using System;
using Catopoly.Controllers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Catopoly.Views
{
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
        [SerializeField] private Button saveButton;
        [SerializeField] private TMP_Text saveText;
        [SerializeField] private Button loadButton;
        [SerializeField] private TMP_Text loadText;

        public event Action OnOpenClicked;
        public event Action OnResumeClicked;
        public event Action OnLanguageToggleClicked;
        public event Action OnSaveClicked;
        public event Action OnLoadClicked;

        private void Awake()
        {
            if (openButton != null)
                openButton.onClick.AddListener(() => OnOpenClicked?.Invoke());

            if (resumeButton != null)
                resumeButton.onClick.AddListener(() => OnResumeClicked?.Invoke());

            if (languageButton != null)
                languageButton.onClick.AddListener(() => OnLanguageToggleClicked?.Invoke());

            if (saveButton != null)
                saveButton.onClick.AddListener(() => OnSaveClicked?.Invoke());

            if (loadButton != null)
                loadButton.onClick.AddListener(() => OnLoadClicked?.Invoke());
        }

        private void OnDestroy()
        {
            if (openButton != null) openButton.onClick.RemoveAllListeners();
            if (resumeButton != null) resumeButton.onClick.RemoveAllListeners();
            if (languageButton != null) languageButton.onClick.RemoveAllListeners();
            if (saveButton != null) saveButton.onClick.RemoveAllListeners();
            if (loadButton != null) loadButton.onClick.RemoveAllListeners();
        }

        public void Show()
        {
            if (pausePanel != null) pausePanel.SetActive(true);
            Time.timeScale = 0f;
        }

        public void Hide()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
            Time.timeScale = 1f;
        }

        public void SetTitle(string text) { if (titleText != null) titleText.text = text; }
        public void SetResumeText(string text) { if (resumeText != null) resumeText.text = text; }
        public void SetLanguageText(string text) { if (languageText != null) languageText.text = text; }
        public void SetSaveText(string text) { if (saveText != null) saveText.text = text; }
        public void SetLoadText(string text) { if (loadText != null) loadText.text = text; }
    }
}