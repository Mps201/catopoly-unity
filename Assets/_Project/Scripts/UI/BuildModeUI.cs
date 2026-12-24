using System;
using UnityEngine;
using UnityEngine.UI;
using Catopoly.Components;
using Catopoly.Data.Enums;

namespace Catopoly.UI
{
    public class BuildModeUI : MonoBehaviour
    {
        [SerializeField] private Color activeColor = new Color(1f, 0.85f, 0.3f, 1f);
        [SerializeField] private Color inactiveColor = new Color(0.3f, 0.3f, 0.3f, 1f);
        [SerializeField] private Color activeTextColor = Color.black;
        [SerializeField] private Color inactiveTextColor = Color.white;

        private Button conveyorButton;
        private Button machineButton;
        private Button boxButton;
        private Button removeButton;
        private Button cancelButton;

        private void Awake()
        {
            conveyorButton = FindButton("ConveyorButton");
            machineButton = FindButton("MachineButton");
            boxButton = FindButton("BoxButton");
            removeButton = FindButton("RemoveButton");
            cancelButton = FindButton("CancelButton");
        }

        private void Start()
        {
            if (GridManager.Instance != null)
            {
                GridManager.Instance.OnBuildModeChanged += UpdateActiveButton;
                UpdateActiveButton(GridManager.Instance.CurrentBuildMode);
            }

            if (conveyorButton != null)
                conveyorButton.onClick.AddListener(() => SetMode(BuildMode.PlaceConveyor));
            if (machineButton != null)
                machineButton.onClick.AddListener(() => SetMode(BuildMode.PlaceMachine));
            if (boxButton != null)
                boxButton.onClick.AddListener(() => SetMode(BuildMode.PlaceBox));
            if (removeButton != null)
                removeButton.onClick.AddListener(() => SetMode(BuildMode.Remove));
            if (cancelButton != null)
                cancelButton.onClick.AddListener(() => SetMode(BuildMode.None));
        }

        private void OnDestroy()
        {
            if (GridManager.Instance != null)
                GridManager.Instance.OnBuildModeChanged -= UpdateActiveButton;
        }

        private void SetMode(BuildMode mode)
        {
            if (GridManager.Instance != null)
                GridManager.Instance.SetBuildMode(mode);
        }

        private void UpdateActiveButton(BuildMode mode)
        {
            SetButtonActive(conveyorButton, mode == BuildMode.PlaceConveyor);
            SetButtonActive(machineButton, mode == BuildMode.PlaceMachine);
            SetButtonActive(boxButton, mode == BuildMode.PlaceBox);
            SetButtonActive(removeButton, mode == BuildMode.Remove);
            SetButtonActive(cancelButton, mode == BuildMode.None);
        }

        private void SetButtonActive(Button button, bool isActive)
        {
            if (button == null) return;

            var image = button.GetComponent<Image>();
            if (image != null)
                image.color = isActive ? activeColor : inactiveColor;

            var text = button.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (text != null)
                text.color = isActive ? activeTextColor : inactiveTextColor;
        }

        private Button FindButton(string name)
        {
            var go = GameObject.Find(name);
            return go != null ? go.GetComponent<Button>() : null;
        }
    }
}