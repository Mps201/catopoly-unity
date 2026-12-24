using Catopoly.Controllers;
using Catopoly.Data.Enums;
using TMPro;
using UnityEngine;

namespace Catopoly.Views
{
    /// <summary>
    /// Представление счётчиков ресурсов: записывает отформатированный
    /// текст в соответствующее поле TMP_Text. Игровой логики не содержит.
    /// </summary>
    public class ResourceCounterView : MonoBehaviour, IResourceCounterView
    {
        [SerializeField] private TMP_Text woolText;
        [SerializeField] private TMP_Text fabricText;
        [SerializeField] private TMP_Text scarfText;
        [SerializeField] private TMP_Text glovesText;

        /// <summary>
        /// Записывает отформатированный текст в поле указанного ресурса.
        /// </summary>
        /// <param name="type">Тип ресурса.</param>
        /// <param name="formattedText">Отформатированный текст счётчика.</param>
        public void SetResourceText(ResourceType type, string formattedText)
        {
            switch (type)
            {
                case ResourceType.Wool:
                    if (woolText != null)
                    {
                        woolText.text = formattedText;
                    }

                    break;
                case ResourceType.Fabric:
                    if (fabricText != null)
                    {
                        fabricText.text = formattedText;
                    }

                    break;
                case ResourceType.Scarf:
                    if (scarfText != null)
                    {
                        scarfText.text = formattedText;
                    }

                    break;
                case ResourceType.Gloves:
                    if (glovesText != null)
                    {
                        glovesText.text = formattedText;
                    }

                    break;
            }
        }
    }
}