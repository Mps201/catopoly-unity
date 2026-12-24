using System;
using System.Collections.Generic;
using Catopoly.Components;
using Catopoly.Controllers;
using Catopoly.Core;
using Catopoly.Data;
using Catopoly.Data.Enums;
using Catopoly.Localization;
using Catopoly.Views;
using Newtonsoft.Json;
using UnityEngine;

namespace Catopoly.UI
{
    /// <summary>
    /// Точка сборки игры: парсит таблицы локализации, создаёт сервис
    /// локализации, адаптеры игровых компонентов к UI-контрактам
    /// и три презентера, связывает их с представлениями на сцене.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Таблицы локализации (JSON)")]
        [SerializeField] private TextAsset ruLocalizationJson;
        [SerializeField] private TextAsset enLocalizationJson;

        [Header("Представления")]
        [SerializeField] private BuildToolbarView buildToolbarView;
        [SerializeField] private CatContextMenuView catContextMenuView;
        [SerializeField] private ResourceCounterView resourceCounterView;
        [SerializeField] private PauseMenuView pauseMenuView;

        [Header("Ввод")]
        [SerializeField] private InputRouter inputRouter;

        private LocalizationService _localization;
        private ResourceManagerAdapter _resourceAdapter;
        private GridBuildAdapter _buildAdapter;
        private CatWorkerAdapter _catAdapter;

        private BuildToolbarPresenter _buildToolbarPresenter;
        private CatMenuPresenter _catMenuPresenter;
        private ResourceCounterPresenter _resourceCounterPresenter;
        private PauseMenuPresenter _pauseMenuPresenter;

        private readonly List<CatWorker> _subscribedCats = new();

        public static LocalizationService CurrentLocalization { get; private set; }

        private void Start()
        {
            _localization = new LocalizationService(ParseTables(), "ru");
            CurrentLocalization = _localization;

            _resourceAdapter = new ResourceManagerAdapter(GetResourceManager());
            _buildAdapter = new GridBuildAdapter(GridManager.Instance);

            _buildToolbarPresenter = new BuildToolbarPresenter(_buildAdapter, buildToolbarView, _localization);
            _catMenuPresenter = new CatMenuPresenter(catContextMenuView, _localization);
            _resourceCounterPresenter = new ResourceCounterPresenter(_resourceAdapter, resourceCounterView, _localization);
            _pauseMenuPresenter = new PauseMenuPresenter(pauseMenuView, _localization);

            inputRouter.Initialize(_catMenuPresenter);

            foreach (CatWorker cat in FindObjectsByType<CatWorker>(FindObjectsSortMode.None))
            {
                cat.OnCatSelected += OnCatSelected;
                _subscribedCats.Add(cat);
            }
        }

        private void OnDestroy()
        {
            foreach (CatWorker cat in _subscribedCats)
            {
                if (cat != null)
                {
                    cat.OnCatSelected -= OnCatSelected;
                }
            }

            _subscribedCats.Clear();

            _catAdapter?.Dispose();
            _catMenuPresenter?.Dispose();
            _buildToolbarPresenter?.Dispose();
            _resourceCounterPresenter?.Dispose();
            _pauseMenuPresenter?.Dispose();
            _resourceAdapter?.Dispose();
            _buildAdapter?.Dispose();
        }

        private void OnCatSelected(CatWorker cat)
        {
            _catAdapter?.Dispose();
            _catAdapter = new CatWorkerAdapter(cat);
            _catMenuPresenter.OpenForCat(_catAdapter);
        }

        private Dictionary<string, Dictionary<string, string>> ParseTables()
        {
            var tables = new Dictionary<string, Dictionary<string, string>>();

            if (ruLocalizationJson != null)
            {
                tables["ru"] = JsonConvert.DeserializeObject<Dictionary<string, string>>(ruLocalizationJson.text);
            }

            if (enLocalizationJson != null)
            {
                tables["en"] = JsonConvert.DeserializeObject<Dictionary<string, string>>(enLocalizationJson.text);
            }

            return tables;
        }

        private static ResourceManager GetResourceManager()
        {
            if (ResourceService.Instance != null && ResourceService.Instance.Manager != null)
            {
                return ResourceService.Instance.Manager;
            }

            return new ResourceManager();
        }

        /// <summary>
        /// Адаптер ResourceManager к контракту IResourceStorage.
        /// </summary>
        private class ResourceManagerAdapter : IResourceStorage, IDisposable
        {
            private readonly ResourceManager _manager;

            public ResourceManagerAdapter(ResourceManager manager)
            {
                _manager = manager;
                _manager.OnCountChanged += OnManagerCountChanged;
            }

            public event Action<ResourceType, int> CountChanged;

            public int GetCount(ResourceType type) => _manager.GetCount(type);

            private void OnManagerCountChanged(ResourceType type, int count)
            {
                CountChanged?.Invoke(type, count);
            }

            public void Dispose()
            {
                _manager.OnCountChanged -= OnManagerCountChanged;
            }
        }

        /// <summary>
        /// Адаптер GridManager к контракту IBuildController.
        /// </summary>
        private class GridBuildAdapter : IBuildController, IDisposable
        {
            private readonly GridManager _grid;

            public GridBuildAdapter(GridManager grid)
            {
                _grid = grid;

                if (_grid != null)
                {
                    _grid.OnBuildModeChanged += OnGridModeChanged;
                }
            }

            public event Action<BuildMode> ModeChanged;

            public BuildMode CurrentMode => _grid != null ? _grid.CurrentBuildMode : BuildMode.None;

            public void SetMode(BuildMode mode) => _grid?.SetBuildMode(mode);

            private void OnGridModeChanged(BuildMode mode)
            {
                ModeChanged?.Invoke(mode);
            }

            public void Dispose()
            {
                if (_grid != null)
                {
                    _grid.OnBuildModeChanged -= OnGridModeChanged;
                }
            }
        }

        /// <summary>
        /// Адаптер CatWorker к контракту ICatAgent.
        /// </summary>
        private class CatWorkerAdapter : ICatAgent, IDisposable
        {
            private readonly CatWorker _worker;
            private bool _disposed;

            public CatWorkerAdapter(CatWorker worker)
            {
                _worker = worker;

                if (_worker != null && _worker.Data != null)
                {
                    _worker.Data.OnStateChanged += OnDataStateChanged;
                    _worker.Data.OnProductionProgressChanged += OnProgressChanged;
                }
            }

            public string Name => _worker != null ? _worker.CatName : string.Empty;

            public CatAction CurrentAction => _worker != null && _worker.Data != null
                ? _worker.Data.Action
                : CatAction.GroomSelf;

            public ResourceType CurrentProduct => _worker != null && _worker.Data != null
                ? _worker.Data.ProductToProduce
                : ResourceType.None;

            public CatWorkerState CurrentState => _worker != null && _worker.Data != null
                ? _worker.Data.State
                : CatWorkerState.Idle;

            public event Action<CatWorkerState> StateChanged;
            public event Action<float> ProgressChanged;

            public void SetAction(CatAction action) => _worker?.SetAction(action);

            public void SetProduct(ResourceType product) => _worker?.SetProduct(product);

            public void SetInputResource(ResourceType input) => _worker?.SetInputResource(input);

            public void SetSourceCell(int x, int y) => _worker?.SetSource(new Vector2Int(x, y));

            public void SetDestinationCell(int x, int y) => _worker?.SetDestination(new Vector2Int(x, y));

            private void OnDataStateChanged(CatWorkerState state)
            {
                StateChanged?.Invoke(state);
            }

            private void OnProgressChanged(float progress)
            {
                ProgressChanged?.Invoke(progress);
            }

            public void Dispose()
            {
                if (_disposed)
                {
                    return;
                }

                if (_worker != null && _worker.Data != null)
                {
                    _worker.Data.OnStateChanged -= OnDataStateChanged;
                    _worker.Data.OnProductionProgressChanged -= OnProgressChanged;
                }

                StateChanged = null;
                ProgressChanged = null;
                _disposed = true;
            }
        }
    }
}