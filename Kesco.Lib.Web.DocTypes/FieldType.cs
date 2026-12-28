using System.Collections.Specialized;
using System.Data;
using Kesco.Lib.Web.Entities;

namespace Kesco.Lib.Web.DocTypes
{
    /// <summary>
    /// Типы полей документов
    /// </summary>
    public class FieldType : Entity
    {
        private static readonly StringDictionary defaultMapping;

        static FieldType()
        {
            defaultMapping = new StringDictionary();
            defaultMapping.Add("КодТипаПоля", "id");
            defaultMapping.Add("ТипПоля", "name");
            defaultMapping.Add("ТипыДанных", "dataTypes");
            defaultMapping.Add("ИмяПоля", "fieldName");
            defaultMapping.Add("НужноЧислоДесятичныхЗнаков", "scaleRequired");
            defaultMapping.Add("НуженURLПоиска", "searchUrlRequired");
            defaultMapping.Add("НуженЗаголовокФормыПоиска", "captionRequired");
            defaultMapping.Add("Сервис", "srvUrl");
            defaultMapping.Add("Сущность", "formUrl");
        }


        public FieldType(string id) : base(id, "DocFldType", Env.DBM_DocType)
        {
            ContextLiver = true;
        }

        public static StringDictionary DefaultMapping
        {
            get { return defaultMapping; }
        }

        public string _Name
        {
            get { return GetProp("name"); }
        }

        public string _SrvUrl
        {
            get { return GetProp("srvUrl"); }
        }

        public string _FormUrl
        {
            get { return GetProp("formUrl"); }
        }

        public string Name
        {
            get { return _Name; }
        }

        public string WebServiceUrl
        {
            get { return _SrvUrl; }
        }

        public string WebFormUrl
        {
            get { return _FormUrl; }
        }

        #region Перечисление ID типов полей

        /// <summary>
        /// Строка
        /// </summary>
        public const string _String = "1";

        /// <summary>
        /// Текст
        /// </summary>
        public const string _Text = "2";

        /// <summary>
        /// Дата
        /// </summary>
        public const string _Date = "5";

        /// <summary>
        /// Месяц
        /// </summary>
        public const string _Month = "6";

        /// <summary>
        /// Число целое
        /// </summary>
        public const string _Int = "7";

        /// <summary>
        /// Число с плавающей точкой
        /// </summary>
        public const string _Float = "8";

        /// <summary>
        /// Флаг
        /// </summary>
        public const string _Flag = "9";

        /// <summary>
        /// Документ - основание
        /// </summary>
        public const string _Doc = "21";

        /// <summary>
        /// Выбор сотрудника
        /// </summary>
        public const string _User = "31";

        /// <summary>
        /// Выбор лица
        /// </summary>
        public const string _Person = "32";

        /// <summary>
        /// Выбор ресурса (в т.ч. валюты)
        /// </summary>
        public const string _Resource = "33";

        /// <summary>
        /// Выбор склада, р/с
        /// </summary>
        public const string _Store = "34";

        /// <summary>
        /// Выбор бизнеспроекта
        /// </summary>
        public const string _BusinessProject = "35";

        /// <summary>
        /// Выбор базиса поставки
        /// </summary>
        public const string _Basis = "36";

        /// <summary>
        /// Выбор территории
        /// </summary>
        public const string _Region = "37";

        /// <summary>
        /// Выбор транспортного узла
        /// </summary>
        public const string _Wessel = "38";

        /// <summary>
        /// Выбор статьи бюджета
        /// </summary>
        public const string _BudjetLine = "39";

        /// <summary>
        /// Дата с неограниченным будущим
        /// </summary>
        public const string _DateInfinit = "51";

        #endregion

        public override void Load()
        {
            var dt = new DataTable();
            Env.DBM_DocType.Find(string.Format(SQLQueries.q_ТипыПолей_ТипПоля, _ID), dt);
            if (dt.Rows.Count == 1) Populate(dt.Rows[0], DefaultMapping);
            else props["unavailable"] = "1";
        }
    }
}