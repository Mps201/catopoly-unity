using System;
using Catopoly.Localization;

namespace Catopoly.Controllers
{
    /// <summary>
    /// Контракт представления меню паузы.
    /// </summary>
    public interface IPauseMenuView
    {
        event Action OnOpenClicked;
        event Action OnResumeClicked;
        event Action OnLanguageToggleClicked;
        event Action OnSaveClicked;
        event Action OnLoadClicked;

        void Show();
        void Hide();
        void SetTitle(string text);
        void SetResumeText(string text);
        void SetLanguageText(string text);
        void SetSaveText(string text);
        void SetLoadText(string text);
    }

    /// <summary>
    /// Презентер меню паузы: открывает и закрывает панель,
    /// переключает язык и обновляет локализованные строки.
    /// Чистый C#-класс, без зависимостей от UnityEngine.
    /// </summary>
    public class PauseMenuPresenter : IDisposable
    {
        private readonly IPauseMenuView _view;
        private readonly LocalizationService _localization;
        private bool _disposed;

        public PauseMenuPresenter(IPauseMenuView view, LocalizationService localization)
        {
            _view = view;
            _localization = localization;

            _view.OnOpenClicked += OnOpenClicked;
            _view.OnResumeClicked += OnResumeClicked;
            _view.OnLanguageToggleClicked += OnLanguageToggleClicked;
            _localization.LanguageChanged += OnLanguageChanged;

            RefreshAll();
        }

        private void OnOpenClicked() => _view.Show();

        private void OnResumeClicked() => _view.Hide();

        private void OnLanguageToggleClicked() => _localization.ToggleLanguage();

        private void OnLanguageChanged() => RefreshAll();

        private void RefreshAll()
        {
            _view.SetTitle(_localization.Get("ui.pause.title"));
            _view.SetResumeText(_localization.Get("ui.pause.resume"));
            _view.SetLanguageText(_localization.Get("ui.lang.toggle"));
            _view.SetSaveText(_localization.Get("ui.save"));
            _view.SetLoadText(_localization.Get("ui.load"));
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _view.OnOpenClicked -= OnOpenClicked;
            _view.OnResumeClicked -= OnResumeClicked;
            _view.OnLanguageToggleClicked -= OnLanguageToggleClicked;
            _localization.LanguageChanged -= OnLanguageChanged;

            _disposed = true;
        }
    }
}