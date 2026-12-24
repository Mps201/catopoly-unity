using System;
using Catopoly.Localization;

namespace Catopoly.Controllers
{
    /// <summary>
    /// Контракт представления меню паузы.
    /// </summary>
    public interface IPauseMenuView
    {
        /// <summary>Срабатывает при нажатии кнопки открытия меню паузы.</summary>
        event Action OnOpenClicked;

        /// <summary>Срабатывает при нажатии кнопки "Продолжить".</summary>
        event Action OnResumeClicked;

        /// <summary>Срабатывает при нажатии кнопки переключения языка.</summary>
        event Action OnLanguageToggleClicked;

        /// <summary>Показывает панель паузы и замораживает игру.</summary>
        void Show();

        /// <summary>Скрывает панель паузы и возобновляет игру.</summary>
        void Hide();

        /// <summary>Обновляет заголовок меню паузы.</summary>
        /// <param name="text">Новый заголовок.</param>
        void SetTitle(string text);

        /// <summary>Обновляет подпись кнопки "Продолжить".</summary>
        /// <param name="text">Новая подпись.</param>
        void SetResumeText(string text);

        /// <summary>Обновляет подпись кнопки переключения языка.</summary>
        /// <param name="text">Новая подпись.</param>
        void SetLanguageText(string text);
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

        /// <summary>
        /// Создаёт презентер, подписывается на клики представления
        /// и смену языка, заполняет строки.
        /// </summary>
        /// <param name="view">Представление меню паузы.</param>
        /// <param name="localization">Сервис локализации.</param>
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

        private void OnOpenClicked()
        {
            _view.Show();
        }

        private void OnResumeClicked()
        {
            _view.Hide();
        }

        private void OnLanguageToggleClicked()
        {
            _localization.ToggleLanguage();
        }

        private void OnLanguageChanged()
        {
            RefreshAll();
        }

        /// <summary>
        /// Обновляет все локализованные строки представления.
        /// </summary>
        private void RefreshAll()
        {
            _view.SetTitle(_localization.Get("ui.pause.title"));
            _view.SetResumeText(_localization.Get("ui.pause.resume"));
            _view.SetLanguageText(_localization.Get("ui.lang.toggle"));
        }

        /// <summary>
        /// Отписывается от событий представления и локализации.
        /// </summary>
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