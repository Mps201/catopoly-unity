using Catopoly.Controllers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Catopoly.Components;

namespace Catopoly.UI
{
    /// <summary>
    /// Маршрутизатор ввода: в режиме ожидания выбора клетки
    /// (CatMenuPresenter.IsWaitingForCellPick) перехватывает клик ЛКМ
    /// по полу, преобразует точку попадания в координату сетки
    /// и передаёт её презентеру.
    /// </summary>
    public class InputRouter : MonoBehaviour
    {
        [Header("Слой пола для raycast")]
        [SerializeField] private LayerMask floorLayer;

        private CatMenuPresenter _presenter;

        /// <summary>
        /// Инициализирует маршрутизатор презентером контекстного меню кота.
        /// </summary>
        /// <param name="presenter">Презентер меню кота.</param>
        public void Initialize(CatMenuPresenter presenter)
        {
            _presenter = presenter;
        }

        private void Update()
        {
            if (_presenter == null || !_presenter.IsWaitingForCellPick)
                return;

            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
                return;

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());

            if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, floorLayer))
                return;

            Vector2Int cell = GridManager.Instance.WorldToCell(hit.point);
            _presenter.OnCellPicked(cell.x, cell.y);
        }
    }
}