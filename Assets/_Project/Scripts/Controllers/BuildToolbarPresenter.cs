using System;
using Catopoly.Core;
using Catopoly.Data.Enums;
using Catopoly.Localization;

namespace Catopoly.Controllers
{
    /// <summary>
    /// Контракт представления панели инструментов строительства.
    /// </summary>
    public interface IBuildToolbarView
    {
        /// <summary>Срабатывает при нажатии кнопки строительства.</summary>
        event Action<BuildMode> OnBuildButtonClicked;

        /// <summary>Подсвечивает активный режим строительства.</summary>
        /// <param name="mode">Активный режим.</param>
        void SetActiveMode(BuildMode mode);

        /// <summary>Обновляет подпись кнопки строительства.</summary>
        /// <param name="mode">Режим кнопки.</param>
        /// <param name="text">Новый текст кнопки.</param>
        void SetButtonText(BuildMode mode, string text);
    }

    /// <summary>
    /// Презентер панели инструментов строительства: связывает контроллер
    /// строительства и локализацию с представлением.
    /// Чистый C#-класс, без зависимостей от UnityEngine.
    /// </summary>
    public class BuildToolbarPresenter : IDisposable
    {
        private static readonly BuildMode[] BuildModes =
        {
            BuildMode.None,
            BuildMode.PlaceConveyor,
            BuildMode.PlaceMachine,
            BuildMode.PlaceBox,
            BuildMode.Remove
        };

        private readonly IBuildController _buildController;
        private readonly IBuildToolbarView _view;
        private readonly LocalizationService _localization;
        private bool _disposed;

        /// <summary>
        /// Создаёт презентер, связывает клики кнопок с контроллером строительства
        /// и локализацией, подписывается на смену режима и языка,
        /// сразу обновляет активный режим и подписи кнопок.
        /// </summary>
        /// <param name="buildController">Контроллер строительного режима.</param>
        /// <param name="view">Представление панели инструментов.</param>
        /// <param name="localization">Сервис локализации.</param>
        public BuildToolbarPresenter(IBuildController buildController, IBuildToolbarView view, LocalizationService localization)
        {
            _buildController = buildController;
            _view = view;
            _localization = localization;

            _view.OnBuildButtonClicked += OnBuildButtonClicked;
            _buildController.ModeChanged += OnModeChanged;
            _localization.LanguageChanged += OnLanguageChanged;

            RefreshAll();
        }

        /// <summary>
        /// Обновляет активный режим и подписи всех кнопок.
        /// </summary>
        public void RefreshAll()
        {
            _view.SetActiveMode(_buildController.CurrentMode);

            foreach (var mode in BuildModes)
            {
                _view.SetButtonText(mode, _localization.Get(GetKeyForMode(mode)));
            }
        }

        private void OnBuildButtonClicked(BuildMode mode)
        {
            _buildController.SetMode(mode);
        }

        private void OnModeChanged(BuildMode mode)
        {
            _view.SetActiveMode(mode);
        }

        private void OnLanguageChanged()
        {
            RefreshAll();
        }

        private static string GetKeyForMode(BuildMode mode)
        {
            switch (mode)
            {
                case BuildMode.PlaceConveyor:
                    return "ui.build.conveyor";
                case BuildMode.PlaceMachine:
                    return "ui.build.machine";
                case BuildMode.PlaceBox:
                    return "ui.build.box";
                case BuildMode.Remove:
                    return "ui.build.remove";
                default:
                    return "ui.build.cancel";
            }
        }

        /// <summary>
        /// Отписывается от событий представления, контроллера строительства
        /// и локализации.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _view.OnBuildButtonClicked -= OnBuildButtonClicked;
            _buildController.ModeChanged -= OnModeChanged;
            _localization.LanguageChanged -= OnLanguageChanged;
            _disposed = true;
        }
    }
}