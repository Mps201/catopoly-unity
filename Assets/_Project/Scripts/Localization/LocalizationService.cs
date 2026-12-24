using System;
using System.Collections.Generic;

namespace Catopoly.Localization
{
    /// <summary>
    /// Сервис локализации: хранение таблиц перевода и переключение языка.
    /// Чистый C#-класс, без зависимостей от UnityEngine.
    /// </summary>
    public class LocalizationService
    {
        private readonly Dictionary<string, Dictionary<string, string>> _tables;
        private string _currentLanguage;

        /// <summary>Код текущего языка.</summary>
        public string CurrentLanguage => _currentLanguage;

        /// <summary>Срабатывает при смене языка.</summary>
        public event Action LanguageChanged;

        /// <summary>
        /// Создаёт сервис локализации.
        /// </summary>
        /// <param name="tables">Таблицы переводов: код языка -> ключ -> строка.</param>
        /// <param name="defaultLanguage">Язык по умолчанию.</param>
        public LocalizationService(Dictionary<string, Dictionary<string, string>> tables, string defaultLanguage = "ru")
        {
            _tables = tables ?? new Dictionary<string, Dictionary<string, string>>();
            _currentLanguage = defaultLanguage;
        }

        /// <summary>
        /// Устанавливает язык, если соответствующая таблица существует и язык отличается от текущего.
        /// </summary>
        /// <param name="languageCode">Код языка (например, "ru" или "en").</param>
        public void SetLanguage(string languageCode)
        {
            if (_tables.ContainsKey(languageCode) && languageCode != _currentLanguage)
            {
                _currentLanguage = languageCode;
                LanguageChanged?.Invoke();
            }
        }

        /// <summary>
        /// Переключает язык между "ru" и "en".
        /// </summary>
        public void ToggleLanguage()
        {
            SetLanguage(_currentLanguage == "ru" ? "en" : "ru");
        }

        /// <summary>
        /// Возвращает переведённую строку по ключу для текущего языка.
        /// Если ключ не найден — возвращает сам ключ.
        /// </summary>
        /// <param name="key">Ключ перевода.</param>
        /// <param name="args">Аргументы для форматирования строки.</param>
        public string Get(string key, params object[] args)
        {
            if (_tables.TryGetValue(_currentLanguage, out var table) &&
                table.TryGetValue(key, out var value))
            {
                if (args != null && args.Length > 0)
                {
                    return string.Format(value, args);
                }

                return value;
            }

            return key;
        }
    }
}