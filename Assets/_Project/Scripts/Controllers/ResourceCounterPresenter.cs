using System;
using Catopoly.Core;
using Catopoly.Data.Enums;
using Catopoly.Localization;

namespace Catopoly.Controllers
{
    /// <summary>
    /// Контракт представления счётчиков ресурсов.
    /// </summary>
    public interface IResourceCounterView
    {
        void SetResourceText(ResourceType type, string formattedText);
    }

    /// <summary>
    /// Презентер счётчиков ресурсов: связывает хранилище ресурсов
    /// и локализацию с представлением.
    /// Чистый C#-класс, без зависимостей от UnityEngine.
    /// </summary>
    public class ResourceCounterPresenter : IDisposable
    {
        private static readonly ResourceType[] TrackedResources =
        {
            ResourceType.Wool,
            ResourceType.Fabric,
            ResourceType.Scarf,
            ResourceType.Gloves
        };

        private readonly IResourceStorage _storage;
        private readonly IResourceCounterView _view;
        private readonly LocalizationService _localization;
        private bool _disposed;

        /// <summary>
        /// Создаёт презентер, подписывается на изменения количества ресурсов
        /// и смену языка, сразу обновляет все счётчики.
        /// </summary>
        /// <param name="storage">Хранилище ресурсов.</param>
        /// <param name="view">Представление счётчиков.</param>
        /// <param name="localization">Сервис локализации.</param>
        public ResourceCounterPresenter(IResourceStorage storage, IResourceCounterView view, LocalizationService localization)
        {
            _storage = storage;
            _view = view;
            _localization = localization;

            _storage.CountChanged += OnCountChanged;
            _localization.LanguageChanged += OnLanguageChanged;

            RefreshAll();
        }

        /// <summary>
        /// Обновляет текст всех отслеживаемых ресурсов.
        /// </summary>
        public void RefreshAll()
        {
            foreach (var t in TrackedResources)
            {
                _view.SetResourceText(t, _localization.Get(
                    "ui.resource.format",
                    _localization.Get("resource." + t),
                    _storage.GetCount(t)));
            }
        }

        private void OnCountChanged(ResourceType type, int count)
        {
            RefreshAll();
        }

        private void OnLanguageChanged()
        {
            RefreshAll();
        }

        /// <summary>
        /// Отписывается от событий хранилища и локализации.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _storage.CountChanged -= OnCountChanged;
            _localization.LanguageChanged -= OnLanguageChanged;
            _disposed = true;
        }
    }
}