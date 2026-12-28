using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;

namespace Kesco.Lib.Web.Config
{
    /// <summary>
    /// Корпоративные настройки, связанные с региональными параметрами: форматы вывода чисел, дат...
    /// </summary>
    public class CorporateCulture
    {
        /// <summary>
        /// Объект для блокировки доступа к словарю культур, когда процесс пытается добавить новый элемент.
        /// </summary>
        private static readonly object culturesWithCorporateSettingsCacheLock = new object();


        /// <summary>
        /// Кеш, содержащий региональные настройки для разных языков, адаптированные к корпоративным настройкам
        /// </summary>
        private static volatile CultureDictionary culturesWithCorporateSettingsCache = new CultureDictionary();


        /// <summary>
        /// Вовзвращает адаптированные региональные настройки
        /// </summary>
        /// <param name="culture">идентификатор культуры</param>
        /// <returns>Сведения об языке и региональных параметрах</returns>
        public static CultureInfo GetCorporateCulture(string culture)
        {
            InitCultureWithCorporateSettings(culture);
            return culturesWithCorporateSettingsCache[culture];
        }


        /// <summary>
        /// Инициализирует языковой стандарт (сведения об языке и региональных параметрах) в соотвествии с корпоративными стандартами
        /// </summary>
        /// <param name="culture">идентификатор культуры</param>
        private static void InitCultureWithCorporateSettings(string culture)
        {
            if (!culturesWithCorporateSettingsCache.ContainsKey(culture))
            {
                lock (culturesWithCorporateSettingsCacheLock)
                {
                    // двойная проверка
                    if (!culturesWithCorporateSettingsCache.ContainsKey(culture))
                    {
                        CultureInfo ci = Kesco.Lib.Web.Config.Settings.ToCorporateCulture(CultureInfo.CreateSpecificCulture(culture));
                        culturesWithCorporateSettingsCache.Add(culture, ci);
                    }
                }
            }
        }

        #region Nested type: CultureDictionary

        /// <summary>
        /// Словарь для хранения региональных настроек (язык --> настройки)
        /// </summary>
        private class CultureDictionary : NameObjectCollectionBase
        {
            private DictionaryEntry _de;

            public CultureDictionary()
            {
            }

            /// <summary>
            /// Adds elements from an IDictionary into the new collection.
            /// </summary>
            public CultureDictionary(IDictionary d, Boolean bReadOnly)
            {
                foreach (DictionaryEntry de in d)
                {
                    BaseAdd((String) de.Key, de.Value);
                }
                IsReadOnly = bReadOnly;
            }

            /// <summary>
            ///  Gets a key-and-value pair (DictionaryEntry) using an index.
            /// </summary>
            public DictionaryEntry this[int index]
            {
                get
                {
                    _de.Key = BaseGetKey(index);
                    _de.Value = BaseGet(index);
                    return (_de);
                }
            }

            public CultureInfo this[String key]
            {
                get { return (CultureInfo) BaseGet(key); }
                set { BaseSet(key, value); }
            }

            public String[] AllKeys
            {
                get { return (BaseGetAllKeys()); }
            }

            public Array AllValues
            {
                get { return (BaseGetAllValues()); }
            }

            public CultureInfo[] AllCultureInfoValues
            {
                get { return ((CultureInfo[]) BaseGetAllValues(Type.GetType("System.Globalization.CultureInfo"))); }
            }

            public Boolean HasKeys
            {
                get { return BaseHasKeys(); }
            }

            public bool ContainsKey(String key)
            {
                foreach (string s in BaseGetAllKeys())
                    if (s == key) return true;

                return false;
            }

            public void Add(String key, CultureInfo value)
            {
                BaseAdd(key, value);
            }

            public void Remove(String key)
            {
                BaseRemove(key);
            }

            public void Remove(int index)
            {
                BaseRemoveAt(index);
            }

            public void Clear()
            {
                BaseClear();
            }
        }

        #endregion
    }
}