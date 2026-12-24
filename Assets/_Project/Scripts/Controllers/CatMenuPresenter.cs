using System;
using Catopoly.Core;
using Catopoly.Data.Enums;
using Catopoly.Localization;

namespace Catopoly.Controllers
{
    /// <summary>
    /// Контракт представления контекстного меню кота.
    /// </summary>
    public interface ICatContextMenuView
    {
        /// <summary>Срабатывает при нажатии кнопки "Умыться".</summary>
        event Action OnGroomClicked;

        /// <summary>Срабатывает при нажатии кнопки "Производить продукт".</summary>
        event Action OnProduceClicked;

        /// <summary>Срабатывает при нажатии кнопки "Работать у станка".</summary>
        event Action OnWorkClicked;

        /// <summary>Срабатывает при выборе ресурса в списке ресурсов.</summary>
        event Action<ResourceType> OnResourceSelected;

        /// <summary>Срабатывает при нажатии кнопки выбора клетки-источника.</summary>
        event Action OnPickSourceClicked;

        /// <summary>Срабатывает при нажатии кнопки выбора клетки-назначения.</summary>
        event Action OnPickDestinationClicked;

        /// <summary>Срабатывает при нажатии кнопки закрытия меню.</summary>
        event Action OnCloseClicked;

        /// <summary>Показывает меню с именем кота.</summary>
        /// <param name="catName">Имя кота.</param>
        void Show(string catName);

        /// <summary>Скрывает меню.</summary>
        void Hide();

        /// <summary>Обновляет текст статуса кота.</summary>
        /// <param name="text">Новый текст статуса.</param>
        void SetStatusText(string text);

        /// <summary>Обновляет подзаголовок с выбранным продуктом кота.</summary>
        /// <param name="text">Локализованное название продукта или пустая строка.</param>
        void SetProductText(string text);

        /// <summary>Обновляет подписи всех кнопок меню.</summary>
        /// <param name="groom">Подпись кнопки "Умыться".</param>
        /// <param name="produce">Подпись кнопки "Производить продукт".</param>
        /// <param name="work">Подпись кнопки "Работать у станка".</param>
        /// <param name="pickSource">Подпись кнопки выбора источника.</param>
        /// <param name="pickDest">Подпись кнопки выбора назначения.</param>
        /// <param name="close">Подпись кнопки закрытия.</param>
        /// <param name="wool">Подпись ресурса "Шерсть".</param>
        /// <param name="fabric">Подпись ресурса "Ткань".</param>
        /// <param name="scarf">Подпись ресурса "Шарф".</param>
        /// <param name="gloves">Подпись ресурса "Варежки".</param>
        void SetStaticLabels(string groom, string produce, string work,
            string pickSource, string pickDest, string close,
            string wool, string fabric, string scarf, string gloves);

        /// <summary>Обновляет подсказку режима выбора клетки.</summary>
        /// <param name="hint">Текст подсказки.</param>
        void SetPickHint(string hint);

        /// <summary>Показывает или скрывает список выбора ресурса.</summary>
        /// <param name="visible">Видимость списка ресурсов.</param>
        void ShowResourcePicker(bool visible);

        /// <summary>Показывает или скрывает панель выбора маршрута.</summary>
        /// <param name="visible">Видимость панели маршрута.</param>
        void ShowRoutePicker(bool visible);
    }

    /// <summary>
    /// Презентер контекстного меню кота: связывает агента-кота
    /// и локализацию с представлением. Обрабатывает выбор действий,
    /// выбор клеток источника и назначения.
    /// Чистый C#-класс, без зависимостей от UnityEngine.
    /// </summary>
    public class CatMenuPresenter : IDisposable
    {
        private enum PickMode
        {
            None,
            Source,
            Destination
        }

        private readonly ICatContextMenuView _view;
        private readonly LocalizationService _localization;
        private ICatAgent _cat;
        private PickMode _pickMode;
        private bool _disposed;

        /// <summary>
        /// Создаёт презентер, подписывается на клики представления
        /// и смену языка.
        /// </summary>
        /// <param name="view">Представление контекстного меню кота.</param>
        /// <param name="localization">Сервис локализации.</param>
        public CatMenuPresenter(ICatContextMenuView view, LocalizationService localization)
        {
            _view = view;
            _localization = localization;

            _view.OnGroomClicked += OnGroomClicked;
            _view.OnProduceClicked += OnProduceClicked;
            _view.OnWorkClicked += OnWorkClicked;
            _view.OnResourceSelected += OnResourceSelected;
            _view.OnPickSourceClicked += OnPickSourceClicked;
            _view.OnPickDestinationClicked += OnPickDestinationClicked;
            _view.OnCloseClicked += OnCloseClicked;
            _localization.LanguageChanged += OnLanguageChanged;
        }

        /// <summary>
        /// true, если презентер ожидает выбора клетки на сетке
        /// (режим выбора источника или назначения).
        /// </summary>
        public bool IsWaitingForCellPick => _pickMode != PickMode.None;

        /// <summary>
        /// Открывает меню для указанного кота: сохраняет агента,
        /// подписывается на его состояние, показывает меню
        /// и обновляет все строки.
        /// </summary>
        /// <param name="cat">Агент-кот.</param>
        public void OpenForCat(ICatAgent cat)
        {
            if (_cat != null)
            {
                _cat.StateChanged -= OnCatStateChanged;
            }

            _cat = cat;
            _pickMode = PickMode.None;

            if (_cat != null)
            {
                _cat.StateChanged += OnCatStateChanged;
                _view.Show(_cat.Name);
            }

            RefreshAll();
        }

        /// <summary>
        /// Обрабатывает выбор клетки на сетке: если презентер ожидает
        /// выбора клетки, сохраняет её как источник или назначение
        /// в зависимости от текущего режима.
        /// </summary>
        /// <param name="x">Координата X клетки.</param>
        /// <param name="y">Координата Y клетки.</param>
        public void OnCellPicked(int x, int y)
        {
            if (_cat == null || _pickMode == PickMode.None)
            {
                return;
            }

            if (_pickMode == PickMode.Source)
            {
                _cat.SetSourceCell(x, y);
            }
            else
            {
                _cat.SetDestinationCell(x, y);
            }

            _pickMode = PickMode.None;
            _view.SetPickHint(string.Empty);
            RefreshStatus();
        }

        private void OnGroomClicked()
        {
            if (_cat == null)
            {
                return;
            }

            _cat.SetAction(CatAction.GroomSelf);
            _view.ShowResourcePicker(false);
            _view.ShowRoutePicker(false);
            _pickMode = PickMode.None;
            RefreshStatus();
        }

        private void OnProduceClicked()
        {
            if (_cat == null)
            {
                return;
            }

            _cat.SetAction(CatAction.ProduceProduct);
            _view.ShowRoutePicker(false);
            _view.ShowResourcePicker(true);
            _pickMode = PickMode.None;
            RefreshStatus();
        }

        private void OnWorkClicked()
        {
            if (_cat == null)
            {
                return;
            }

            _cat.SetAction(CatAction.WorkAtMachine);
            _view.ShowResourcePicker(false);
            _view.ShowRoutePicker(true);
            _pickMode = PickMode.None;
            RefreshStatus();
        }

        private void OnResourceSelected(ResourceType resource)
        {
            if (_cat == null)
            {
                return;
            }

            _cat.SetProduct(resource);
            _view.ShowResourcePicker(false);
            RefreshStatus();
        }

        private void OnPickSourceClicked()
        {
            if (_cat == null)
            {
                return;
            }

            _pickMode = PickMode.Source;
            _view.SetPickHint(_localization.Get("ui.cat.pick.source"));
        }

        private void OnPickDestinationClicked()
        {
            if (_cat == null)
            {
                return;
            }

            _pickMode = PickMode.Destination;
            _view.SetPickHint(_localization.Get("ui.cat.pick.destination"));
        }

        private void OnCloseClicked()
        {
            Close();
        }

        private void OnLanguageChanged()
        {
            RefreshAll();
        }

        private void OnCatStateChanged(CatWorkerState state)
        {
            RefreshStatus();
        }

        /// <summary>
        /// Обновляет все строки представления: статические подписи,
        /// статус и подсказку выбора клетки.
        /// </summary>
        private void RefreshAll()
        {
            _view.SetStaticLabels(
                _localization.Get("ui.cat.groom"),
                _localization.Get("ui.cat.produce"),
                _localization.Get("ui.cat.work"),
                _localization.Get("cat.route.source"),
                _localization.Get("cat.route.destination"),
                _localization.Get("ui.cat.close"),
                _localization.Get("resource." + ResourceType.Wool),
                _localization.Get("resource." + ResourceType.Fabric),
                _localization.Get("resource." + ResourceType.Scarf),
                _localization.Get("resource." + ResourceType.Gloves));

            RefreshStatus();

            if (_pickMode == PickMode.Source)
            {
                _view.SetPickHint(_localization.Get("ui.cat.pick.source"));
            }
            else if (_pickMode == PickMode.Destination)
            {
                _view.SetPickHint(_localization.Get("ui.cat.pick.destination"));
            }
            else
            {
                _view.SetPickHint(string.Empty);
            }
        }

        /// <summary>
        /// Обновляет текст статуса кота по его текущему состоянию
        /// и подзаголовок с выбранным продуктом.
        /// </summary>
        private void RefreshStatus()
        {
            if (_cat == null)
            {
                return;
            }

            _view.SetStatusText(_localization.Get(GetStatusKey(_cat.CurrentState)));
            _view.SetProductText(GetProductText());
        }

        /// <summary>
        /// Возвращает локализованное название выбранного продукта кота
        /// или пустую строку, если продукт не выбран.
        /// </summary>
        private string GetProductText()
        {
            if (_cat == null || _cat.CurrentProduct == ResourceType.None)
            {
                return string.Empty;
            }

            return _localization.Get("resource." + _cat.CurrentProduct);
        }

        private static string GetStatusKey(CatWorkerState state)
        {
            switch (state)
            {
                case CatWorkerState.GoingToSource:
                    return "ui.cat.state.going.to.source";
                case CatWorkerState.Working:
                    return "ui.cat.state.working";
                case CatWorkerState.GoingToDestination:
                    return "ui.cat.state.going.to.destination";
                default:
                    return "ui.cat.state.idle";
            }
        }

        /// <summary>
        /// Закрывает меню: сбрасывает режим выбора клетки,
        /// скрывает меню и отписывается от состояния кота.
        /// </summary>
        private void Close()
        {
            _pickMode = PickMode.None;

            if (_cat != null)
            {
                _cat.StateChanged -= OnCatStateChanged;
                _cat = null;
            }

            _view.ShowResourcePicker(false);
            _view.ShowRoutePicker(false);
            _view.Hide();
        }

        /// <summary>
        /// Отписывается от событий представления, локализации
        /// и агента-кота.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _view.OnGroomClicked -= OnGroomClicked;
            _view.OnProduceClicked -= OnProduceClicked;
            _view.OnWorkClicked -= OnWorkClicked;
            _view.OnResourceSelected -= OnResourceSelected;
            _view.OnPickSourceClicked -= OnPickSourceClicked;
            _view.OnPickDestinationClicked -= OnPickDestinationClicked;
            _view.OnCloseClicked -= OnCloseClicked;
            _localization.LanguageChanged -= OnLanguageChanged;

            if (_cat != null)
            {
                _cat.StateChanged -= OnCatStateChanged;
                _cat = null;
            }

            _disposed = true;
        }
    }
}