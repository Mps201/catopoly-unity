using System;
using Catopoly.UI;
using Catopoly.Views;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Catopoly.EditorTools
{
    /// <summary>
    /// Editor-инструмент сборки UI-сцены: пересоздаёт Canvas, EventSystem,
    /// панели интерфейса и объект GameBootstrap со всеми ссылками.
    /// </summary>
    public static class UiSceneBuilder
    {
        private const string CanvasName = "Canvas";
        private const string EventSystemName = "EventSystem";
        private const string BootstrapName = "GameBootstrap";
        private const string ToolbarName = "BottomToolbar";
        private const string ResourcesName = "TopRightResources";
        private const string CatMenuName = "CatContextMenu";
        private const string ResourcePickerName = "ResourcePicker";
        private const string RoutePickerName = "RoutePicker";
        private const string PauseButtonName = "PauseButton";
        private const string PauseMenuName = "PauseMenu";
        private const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        private const string RuJsonPath = "Assets/_Project/Localization/ru.json";
        private const string EnJsonPath = "Assets/_Project/Localization/en.json";

        /// <summary>Тёмный цвет кнопок интерфейса (#36393F).</summary>
        private static readonly Color ButtonColor = new Color(54f / 255f, 57f / 255f, 63f / 255f);

        /// <summary>Красный цвет кнопки закрытия.</summary>
        private static readonly Color CloseButtonColor = new Color(200f / 255f, 60f / 255f, 60f / 255f);

        [MenuItem("Tools/Catopoly/Rebuild UI")]
        private static void RebuildUi()
        {
            var scene = EditorSceneManager.GetActiveScene();

            RemoveOldUi();

            CreateEventSystem();
            Transform canvas = CreateCanvas();

            BuildToolbarView toolbarView = CreateBottomToolbar(canvas);
            ResourceCounterView resourceCounterView = CreateTopRightResources(canvas);
            CatContextMenuView catContextMenuView = CreateCatContextMenu(canvas);
            PauseMenuView pauseMenuView = CreatePauseMenu(canvas);

            CreateBootstrap(toolbarView, resourceCounterView, catContextMenuView, pauseMenuView);

            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[Catopoly] UI rebuilt: Canvas, EventSystem, панели и GameBootstrap созданы.");
        }

        /// <summary>
        /// Удаляет со сцены старые Canvas, EventSystem и объект GameBootstrap.
        /// </summary>
        private static void RemoveOldUi()
        {
            foreach (EventSystem eventSystem in UnityEngine.Object.FindObjectsByType<EventSystem>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                UnityEngine.Object.DestroyImmediate(eventSystem.gameObject);
            }

            foreach (Canvas canvas in UnityEngine.Object.FindObjectsByType<Canvas>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                UnityEngine.Object.DestroyImmediate(canvas.gameObject);
            }

            foreach (Transform transform in UnityEngine.Object.FindObjectsByType<Transform>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (transform.name == BootstrapName)
                {
                    UnityEngine.Object.DestroyImmediate(transform.gameObject);
                }
            }
        }

        /// <summary>
        /// Создаёт EventSystem с InputSystemUIInputModule.
        /// </summary>
        private static void CreateEventSystem()
        {
            var go = new GameObject(EventSystemName);
            go.AddComponent<EventSystem>();

            // EventSystem автоматически добавляет StandaloneInputModule — заменяем на Input System.
            StandaloneInputModule legacy = go.GetComponent<StandaloneInputModule>();
            if (legacy != null)
            {
                UnityEngine.Object.DestroyImmediate(legacy);
            }

            go.AddComponent<InputSystemUIInputModule>();
        }

        /// <summary>
        /// Создаёт Canvas (ScreenSpaceOverlay, 1920x1080, matchWidthOrHeight = 0.5).
        /// </summary>
        private static Transform CreateCanvas()
        {
            var go = new GameObject(CanvasName,
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            return go.transform;
        }

        /// <summary>
        /// Создаёт панель инструментов на всю ширину экрана снизу
        /// с 5 кнопками строительства и BuildToolbarView.
        /// </summary>
        private static BuildToolbarView CreateBottomToolbar(Transform canvas)
        {
            Transform toolbar = CreatePanel(canvas, ToolbarName, ButtonColor);

            RectTransform rt = toolbar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = new Vector2(0f, 70f);

            HorizontalLayoutGroup layout = toolbar.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 12f;
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            GameObject conveyor = CreateButton(toolbar, "ConveyorButton", "Конвейер", new Vector2(156f, 48f), ButtonColor, 20f);
            GameObject machine = CreateButton(toolbar, "MachineButton", "Станок", new Vector2(156f, 48f), ButtonColor, 20f);
            GameObject box = CreateButton(toolbar, "BoxButton", "Коробка", new Vector2(156f, 48f), ButtonColor, 20f);
            GameObject remove = CreateButton(toolbar, "RemoveButton", "Удалить", new Vector2(156f, 48f), ButtonColor, 20f);
            GameObject cancel = CreateButton(toolbar, "CancelButton", "Отмена", new Vector2(156f, 48f), ButtonColor, 20f);

            var view = toolbar.gameObject.AddComponent<BuildToolbarView>();

            var so = new SerializedObject(view);
            SetObjectRef(so, "conveyorButton", conveyor.GetComponent<Button>());
            SetObjectRef(so, "machineButton", machine.GetComponent<Button>());
            SetObjectRef(so, "boxButton", box.GetComponent<Button>());
            SetObjectRef(so, "removeButton", remove.GetComponent<Button>());
            SetObjectRef(so, "cancelButton", cancel.GetComponent<Button>());
            SetObjectRef(so, "conveyorText", GetLabel(conveyor));
            SetObjectRef(so, "machineText", GetLabel(machine));
            SetObjectRef(so, "boxText", GetLabel(box));
            SetObjectRef(so, "removeText", GetLabel(remove));
            SetObjectRef(so, "cancelText", GetLabel(cancel));
            so.ApplyModifiedPropertiesWithoutUndo();

            return view;
        }

        /// <summary>
        /// Создаёт панель счётчиков ресурсов в правом верхнем углу
        /// с ResourceCounterView и четырьмя подписями.
        /// </summary>
        private static ResourceCounterView CreateTopRightResources(Transform canvas)
        {
            Transform panel = CreatePanel(canvas, ResourcesName, new Color(0f, 0f, 0f, 0.5f));

            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-20f, -20f);
            rt.sizeDelta = new Vector2(210f, 150f);

            VerticalLayoutGroup layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 6f;
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            GameObject wool = CreateText(panel, "WoolText", "Шерсть: 0", 18f);
            GameObject fabric = CreateText(panel, "FabricText", "Ткань: 0", 18f);
            GameObject scarf = CreateText(panel, "ScarfText", "Шарф: 0", 18f);
            GameObject gloves = CreateText(panel, "GlovesText", "Перчатки: 0", 18f);

            foreach (GameObject text in new[] { wool, fabric, scarf, gloves })
            {
                SetTextSize(text, new Vector2(194f, 28f));
            }

            var view = panel.gameObject.AddComponent<ResourceCounterView>();

            var so = new SerializedObject(view);
            SetObjectRef(so, "woolText", wool.GetComponent<TMP_Text>());
            SetObjectRef(so, "fabricText", fabric.GetComponent<TMP_Text>());
            SetObjectRef(so, "scarfText", scarf.GetComponent<TMP_Text>());
            SetObjectRef(so, "glovesText", gloves.GetComponent<TMP_Text>());
            so.ApplyModifiedPropertiesWithoutUndo();

            return view;
        }
        /// <summary>
        /// Создаёт контекстное меню кота у левого края экрана (скрытое по умолчанию)
        /// с подзаголовком продукта, компактным крестиком закрытия в правом верхнем
        /// углу и подпанелями выбора ресурса и маршрута.
        /// </summary>
        private static CatContextMenuView CreateCatContextMenu(Transform canvas)
        {
            Transform menu = CreatePanel(canvas, CatMenuName, new Color(0.15f, 0.15f, 0.15f, 0.95f));

            RectTransform rt = menu.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(20f, 0f);
            rt.sizeDelta = new Vector2(270f, 0f);

            ContentSizeFitter fitter = menu.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            VerticalLayoutGroup layout = menu.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.spacing = 8f;
            layout.padding = new RectOffset(16, 16, 16, 16);
            layout.childControlWidth = false;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            // Заголовок компактный и уже на 40 px (238 - 198), чтобы длинное
            // имя кота ("Cat Test Groomer") не наезжало на кнопку закрытия.
            GameObject catName = CreateText(menu, "CatNameText", "Кот", 18f);
            GameObject status = CreateText(menu, "StatusText", "Статус", 20f);
            GameObject product = CreateText(menu, "ProductText", string.Empty, 18f);
            GameObject pickHint = CreateText(menu, "PickHintText", string.Empty, 16f);
            SetTextSize(catName, new Vector2(198f, 32f));
            SetTextSize(status, new Vector2(238f, 28f));
            SetTextSize(product, new Vector2(238f, 26f));
            SetTextSize(pickHint, new Vector2(238f, 24f));

            LayoutElement nameLayout = catName.AddComponent<LayoutElement>();
            nameLayout.flexibleWidth = 0f;
            nameLayout.minWidth = 198f;
            nameLayout.preferredWidth = 198f;
            nameLayout.minHeight = 38f;
            nameLayout.preferredHeight = 38f;
            SetMinHeight(status, 38f);
            SetMinHeight(product, 38f);
            SetMinHeight(pickHint, 38f);

            GameObject groom = CreateButton(menu, "GroomButton", "Вычёсывать шерсть", new Vector2(238f, 48f), ButtonColor, 20f);
            GameObject produce = CreateButton(menu, "ProduceButton", "Производить продукт", new Vector2(238f, 48f), ButtonColor, 20f);
            GameObject work = CreateButton(menu, "WorkButton", "Работать у станка", new Vector2(238f, 48f), ButtonColor, 20f);
            SetMinHeight(groom, 38f);
            SetMinHeight(produce, 38f);
            SetMinHeight(work, 38f);

            // Компактный крестик закрытия в правом верхнем углу карточки.
            // Используется латинская "X": глиф \u2715 отсутствует в LiberationSans SDF.
            GameObject close = CreateButton(menu, "CloseButton", "X", new Vector2(32f, 32f), CloseButtonColor, 20f);
            RectTransform closeRt = close.GetComponent<RectTransform>();
            closeRt.anchorMin = new Vector2(1f, 1f);
            closeRt.anchorMax = new Vector2(1f, 1f);
            closeRt.pivot = new Vector2(1f, 1f);
            closeRt.anchoredPosition = new Vector2(-8f, -8f);
            LayoutElement closeLayout = close.AddComponent<LayoutElement>();
            closeLayout.ignoreLayout = true;

            // Подпанель выбора ресурса (скрыта по умолчанию).
            Transform resourcePicker = CreatePanel(menu, ResourcePickerName, new Color(0.25f, 0.25f, 0.25f, 0.9f));
            RectTransform pickerRt = resourcePicker.GetComponent<RectTransform>();
            pickerRt.sizeDelta = new Vector2(238f, 44f);
            HorizontalLayoutGroup pickerLayout = resourcePicker.gameObject.AddComponent<HorizontalLayoutGroup>();
            pickerLayout.childAlignment = TextAnchor.MiddleCenter;
            pickerLayout.spacing = 6f;
            pickerLayout.childControlWidth = false;
            pickerLayout.childControlHeight = false;
            pickerLayout.childForceExpandWidth = false;
            pickerLayout.childForceExpandHeight = false;

            GameObject wool = CreateButton(resourcePicker, "WoolButton", "Шерсть", new Vector2(54f, 44f), ButtonColor, 14f);
            GameObject fabric = CreateButton(resourcePicker, "FabricButton", "Ткань", new Vector2(54f, 44f), ButtonColor, 14f);
            GameObject scarf = CreateButton(resourcePicker, "ScarfButton", "Шарф", new Vector2(54f, 44f), ButtonColor, 14f);
            GameObject gloves = CreateButton(resourcePicker, "GlovesButton", "Перчатки", new Vector2(54f, 44f), ButtonColor, 14f);
            SetMinHeight(wool, 38f);
            SetMinHeight(fabric, 38f);
            SetMinHeight(scarf, 38f);
            SetMinHeight(gloves, 38f);
            resourcePicker.gameObject.SetActive(false);

            // Подпанель выбора маршрута (скрыта по умолчанию).
            Transform routePicker = CreatePanel(menu, RoutePickerName, new Color(0.25f, 0.25f, 0.25f, 0.9f));
            RectTransform routeRt = routePicker.GetComponent<RectTransform>();
            routeRt.sizeDelta = new Vector2(238f, 44f);
            HorizontalLayoutGroup routeLayout = routePicker.gameObject.AddComponent<HorizontalLayoutGroup>();
            routeLayout.childAlignment = TextAnchor.MiddleCenter;
            routeLayout.spacing = 6f;
            routeLayout.childControlWidth = false;
            routeLayout.childControlHeight = false;
            routeLayout.childForceExpandWidth = false;
            routeLayout.childForceExpandHeight = false;

            // Короткие подписи кнопок маршрута: длинные подсказки наезжали
            // на соседние кнопки, поэтому включён перенос и автоподбор
            // размера шрифта (12–16 px).
            GameObject source = CreateButton(routePicker, "SourceButton", "Источник", new Vector2(116f, 44f), ButtonColor, 14f);
            GameObject destination = CreateButton(routePicker, "DestinationButton", "Назначение", new Vector2(116f, 44f), ButtonColor, 14f);
            EnableLabelAutoSizing(source, 12f, 16f);
            EnableLabelAutoSizing(destination, 12f, 16f);
            SetMinHeight(source, 38f);
            SetMinHeight(destination, 38f);
            routePicker.gameObject.SetActive(false);

            var view = menu.gameObject.AddComponent<CatContextMenuView>();

            var so = new SerializedObject(view);
            SetObjectRef(so, "rootPanel", menu.gameObject);
            SetObjectRef(so, "catNameText", catName.GetComponent<TMP_Text>());
            SetObjectRef(so, "statusText", status.GetComponent<TMP_Text>());
            SetObjectRef(so, "productText", product.GetComponent<TMP_Text>());
            SetObjectRef(so, "pickHintText", pickHint.GetComponent<TMP_Text>());
            SetObjectRef(so, "groomButton", groom.GetComponent<Button>());
            SetObjectRef(so, "produceButton", produce.GetComponent<Button>());
            SetObjectRef(so, "workButton", work.GetComponent<Button>());
            SetObjectRef(so, "closeButton", close.GetComponent<Button>());
            SetObjectRef(so, "groomText", GetLabel(groom));
            SetObjectRef(so, "produceText", GetLabel(produce));
            SetObjectRef(so, "workText", GetLabel(work));
            SetObjectRef(so, "resourcePickerPanel", resourcePicker.gameObject);
            SetObjectRef(so, "woolButton", wool.GetComponent<Button>());
            SetObjectRef(so, "fabricButton", fabric.GetComponent<Button>());
            SetObjectRef(so, "scarfButton", scarf.GetComponent<Button>());
            SetObjectRef(so, "glovesButton", gloves.GetComponent<Button>());
            SetObjectRef(so, "woolText", GetLabel(wool));
            SetObjectRef(so, "fabricText", GetLabel(fabric));
            SetObjectRef(so, "scarfText", GetLabel(scarf));
            SetObjectRef(so, "glovesText", GetLabel(gloves));
            SetObjectRef(so, "routePickerPanel", routePicker.gameObject);
            SetObjectRef(so, "sourceButton", source.GetComponent<Button>());
            SetObjectRef(so, "destinationButton", destination.GetComponent<Button>());
            SetObjectRef(so, "sourceText", GetLabel(source));
            SetObjectRef(so, "destinationText", GetLabel(destination));
            so.ApplyModifiedPropertiesWithoutUndo();

            // Меню скрыто по умолчанию.
            menu.gameObject.SetActive(false);

            return view;
        }

        /// <summary>
        /// Создаёт кнопку паузы "≡" в левом верхнем углу и скрытую
        /// центрированную панель паузы с кнопками Resume и языка,
        /// а также PauseMenuView.
        /// </summary>
        private static PauseMenuView CreatePauseMenu(Transform canvas)
        {
            // Кнопка открытия меню паузы.
            GameObject openButton = CreateButton(canvas, PauseButtonName, "≡", new Vector2(48f, 48f), ButtonColor, 24f);
            RectTransform openRt = openButton.GetComponent<RectTransform>();
            openRt.anchorMin = new Vector2(0f, 1f);
            openRt.anchorMax = new Vector2(0f, 1f);
            openRt.pivot = new Vector2(0f, 1f);
            openRt.anchoredPosition = new Vector2(20f, -20f);

            // Панель паузы (скрыта по умолчанию).
            Transform panel = CreatePanel(canvas, PauseMenuName, new Color(0.1f, 0.1f, 0.12f, 0.95f));
            RectTransform panelRt = panel.GetComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0.5f, 0.5f);
            panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.anchoredPosition = Vector2.zero;
            panelRt.sizeDelta = new Vector2(400f, 320f);

            VerticalLayoutGroup layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 16f;
            layout.padding = new RectOffset(24, 24, 24, 24);
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            GameObject title = CreateText(panel, "TitleText", "Пауза", 32f);
            SetTextSize(title, new Vector2(352f, 44f));

            GameObject resume = CreateButton(panel, "ResumeButton", "Продолжить", new Vector2(352f, 56f), ButtonColor, 22f);
            GameObject language = CreateButton(panel, "LanguageButton", "Язык: Русский", new Vector2(352f, 56f), ButtonColor, 22f);

            // PauseMenuView висит на всегда активной кнопке: панель паузы скрыта
            // по умолчанию, поэтому Awake() на скрытом объекте не вызвался бы
            // и подписка openButton.onClick не произошла бы.
            var view = openButton.AddComponent<PauseMenuView>();

            var so = new SerializedObject(view);
            SetObjectRef(so, "openButton", openButton.GetComponent<Button>());
            SetObjectRef(so, "pausePanel", panel.gameObject);
            SetObjectRef(so, "titleText", title.GetComponent<TMP_Text>());
            SetObjectRef(so, "resumeButton", resume.GetComponent<Button>());
            SetObjectRef(so, "resumeText", GetLabel(resume));
            SetObjectRef(so, "languageButton", language.GetComponent<Button>());
            SetObjectRef(so, "languageText", GetLabel(language));
            so.ApplyModifiedPropertiesWithoutUndo();

            panel.gameObject.SetActive(false);

            // Кнопка паузы — последний ребёнок Canvas, чтобы рисоваться
            // поверх остальных панелей и не быть перекрытой.
            openButton.transform.SetAsLastSibling();

            return view;
        }

        /// <summary>
        /// Создаёт объект GameBootstrap с InputRouter и GameBootstrap,
        /// проставляя все ссылки.
        /// </summary>
        private static void CreateBootstrap(BuildToolbarView toolbarView,
            ResourceCounterView resourceCounterView, CatContextMenuView catContextMenuView,
            PauseMenuView pauseMenuView)
        {
            var go = new GameObject(BootstrapName);

            InputRouter inputRouter = go.AddComponent<InputRouter>();
            var routerSo = new SerializedObject(inputRouter);
            routerSo.FindProperty("floorLayer").intValue = LayerMask.GetMask("Floor");
            routerSo.ApplyModifiedPropertiesWithoutUndo();

            GameBootstrap bootstrap = go.AddComponent<GameBootstrap>();
            var so = new SerializedObject(bootstrap);
            SetObjectRef(so, "ruLocalizationJson", AssetDatabase.LoadAssetAtPath<TextAsset>(RuJsonPath));
            SetObjectRef(so, "enLocalizationJson", AssetDatabase.LoadAssetAtPath<TextAsset>(EnJsonPath));
            SetObjectRef(so, "buildToolbarView", toolbarView);
            SetObjectRef(so, "catContextMenuView", catContextMenuView);
            SetObjectRef(so, "resourceCounterView", resourceCounterView);
            SetObjectRef(so, "pauseMenuView", pauseMenuView);
            SetObjectRef(so, "inputRouter", inputRouter);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Создаёт UI-панель с Image-подложкой.
        /// </summary>
        private static Transform CreatePanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            Image image = go.AddComponent<Image>();
            image.color = color;

            return go.transform;
        }

        /// <summary>
        /// Создаёт кнопку с TMP-подписью (дочет "Label").
        /// </summary>
        private static GameObject CreateButton(Transform parent, string name, string label, Vector2 size,
            Color? color = null, float labelSize = 24f)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;

            Image image = go.AddComponent<Image>();
            image.color = color ?? new Color(0.3f, 0.3f, 0.35f, 1f);
            // Клик должна перехватывать именно подложка кнопки,
            // дочерний TMP-текст не должен блокировать нажатие.
            image.raycastTarget = true;

            Button button = go.AddComponent<Button>();
            button.targetGraphic = image;

            GameObject labelGo = CreateText(go.transform, "Label", label, labelSize);
            RectTransform labelRt = labelGo.GetComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;

            return go;
        }

        /// <summary>
        /// Создаёт TMP_Text с шрифтом проекта.
        /// </summary>
        private static GameObject CreateText(Transform parent, string name, string text, float fontSize)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);

            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.font = GetFont();
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.text = text;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.enableWordWrapping = false;
            tmp.raycastTarget = false;

            return go;
        }

        /// <summary>
        /// Включает на TMP-подписи кнопки перенос строк и автоподбор
        /// размера шрифта в заданном диапазоне, чтобы текст не выходил
        /// за пределы кнопки и не наезжал на соседние элементы.
        /// </summary>
        private static void EnableLabelAutoSizing(GameObject button, float fontSizeMin, float fontSizeMax)
        {
            TMP_Text label = GetLabel(button);

            if (label == null)
            {
                return;
            }

            label.enableWordWrapping = true;
            label.enableAutoSizing = true;
            label.fontSizeMin = fontSizeMin;
            label.fontSizeMax = fontSizeMax;
        }

        /// <summary>
        /// Возвращает TMP-подпись кнопки (дочет "Label").
        /// </summary>
        private static TMP_Text GetLabel(GameObject button)
        {
            Transform label = button.transform.Find("Label");
            return label != null ? label.GetComponent<TMP_Text>() : null;
        }

        /// <summary>
        /// Задаёт размер TMP-текста.
        /// </summary>
        private static void SetTextSize(GameObject text, Vector2 size)
        {
            text.GetComponent<RectTransform>().sizeDelta = size;
        }

        /// <summary>
        /// Добавляет LayoutElement с минимальной и предпочтительной высотой,
        /// чтобы VerticalLayoutGroup вместе с ContentSizeFitter не схлопывал
        /// кнопки и тексты в ноль.
        /// </summary>
        private static void SetMinHeight(GameObject go, float height)
        {
            LayoutElement layout = go.AddComponent<LayoutElement>();
            layout.minHeight = height;
            layout.preferredHeight = height;
        }

        /// <summary>
        /// Возвращает TMP-шрифт проекта (LiberationSans SDF, fallback — настройки TMP).
        /// </summary>
        private static TMP_FontAsset GetFont()
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

            if (font == null)
            {
                font = TMP_Settings.defaultFontAsset;
            }

            return font;
        }

        /// <summary>
        /// Проставляет ссылку на объект в сериализуемом поле.
        /// </summary>
        private static void SetObjectRef(SerializedObject so, string property, UnityEngine.Object value)
        {
            SerializedProperty prop = so.FindProperty(property);

            if (prop != null)
            {
                prop.objectReferenceValue = value;
            }
            else
            {
                Debug.LogWarning($"[Catopoly] Поле '{property}' не найдено у {so.targetObject.GetType().Name}.");
            }
        }
    }
}