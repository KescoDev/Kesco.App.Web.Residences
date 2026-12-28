using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.ConvertExtention;
using Kesco.Lib.Web.Entities;

namespace Kesco.Lib.Web.DocTypes
{
    public enum NumGenTypes
    {
        CanNotBeGenerated = 0,
        CanBeGenerated = 1,
        MustBeGenerated = 2
    }

    /// <summary>
    /// Типы документов
    /// </summary>
    public class DocType : TreeNodeEntity
    {
        private static readonly StringDictionary defaultMapping;

        public static StringCollection _Realization;

        static DocType()
        {
            defaultMapping = new StringDictionary();
            defaultMapping.Add("КодТипаДокумента", "id");
            defaultMapping.Add("ТипДокумента", "name");
            defaultMapping.Add("TypeDoc", "nameEng");
            defaultMapping.Add("TypeDocEt", "nameEst");
            defaultMapping.Add("NameExist", "nameExist");
            defaultMapping.Add("ИмяПредставления", "view");
            defaultMapping.Add("НаличиеФормы", "hasForm");
            defaultMapping.Add("URL", "url");
            defaultMapping.Add("SearchURL", "searchUrl");
            defaultMapping.Add("HelpURL", "helpUrl");
            defaultMapping.Add("Исходящий", "isOutgoing");
            defaultMapping.Add("Бухгалтерский", "buh");
            defaultMapping.Add("БухгалтерскийСправочник", "buhdir");


            defaultMapping.Add("ТипАвтогенерацииНомера", "numGenType");
            defaultMapping.Add("АлгоритмАвтогенерацииНомера", "numGenMethod");
            defaultMapping.Add("Parent", "parent");
            defaultMapping.Add("L", "l");
            defaultMapping.Add("R", "r");
            defaultMapping.Add("Изменил", "editor");
            defaultMapping.Add("Изменено", "edited");


            _Realization = new StringCollection();
            _Realization.Add(_TTN);
            _Realization.Add(_ActUSL);
            _Realization.Add(_Claim);
        }


        public DocType(string id) : base(id, "DocType", Env.DBM_DocType)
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

        public string _NameEng
        {
            get { return GetProp("nameEng"); }
        }

        public string _NameEst
        {
            get { return GetProp("nameEst"); }
        }

        public bool NameExist
        {
            get { return GetProp("nameExist").Equals("1"); }
        }

        public string _NumGenMethod
        {
            get { return GetProp("numGenMethod"); }
        }

        public string _NumGenType
        {
            get { return GetProp("numGenType"); }
        }

        public bool HasForm
        {
            get { return GetProp("hasForm").Equals("1"); }
        }

        public string _Url
        {
            get { return GetProp("url"); }
        }

        public string _HelpUrl
        {
            get { return GetProp("helpUrl"); }
        }

        public string _ViewName
        {
            get { return GetProp("view"); }
        }

        public string _Buh
        {
            get { return GetProp("buh"); }
        }

        public string _BuhDir
        {
            get { return GetProp("buhdir"); }
        }

        public bool IsBuh
        {
            get { return !_Buh.Equals("0"); }
        }

        public bool IsBuhDir
        {
            get { return !_BuhDir.Equals(""); }
        }

        public string _Fields
        {
            get
            {
                if (!props.ContainsKey("fields")) LoadFields();
                return props["fields"];
            }
        }


        public string _PrintForms
        {
            get
            {
                if (!props.ContainsKey("printForms")) LoadPrintForms();
                return props["printForms"];
            }
        }


        public override TreeNodeEntity[] TreeNodeChildren
        {
            get { return Children; }
        }

        public DocType[] Children
        {
            get
            {
                StringCollection col = Convert.Str2Collection(_Children);
                var children = new DocType[col.Count];
                for (int i = 0; i < children.Length; i++) children[i] = new DocType(col[i]);
                return children;
            }
        }

        public string Name
        {
            get { return _Name; }
        }

        public string NameEng
        {
            get { return _NameEng; }
        }

        public string NameEst
        {
            get { return _NameEst; }
        }

        public DocType Parent
        {
            get { return _Parent.Length > 0 ? new DocType(_Parent) : null; }
        }

        public override TreeNodeEntity TreeNodeParent
        {
            get { return Parent; }
        }

        public NumGenTypes NumGenType
        {
            get
            {
                if (_NumGenType.Length == 0) return NumGenTypes.CanNotBeGenerated;
                int ngt = int.Parse(_NumGenType);
                if (ngt > 2) return new DocType(_NumGenType).NumGenType;
                return (NumGenTypes) ngt;
            }
        }


        public Field[] Fields
        {
            get
            {
                MatchCollection m = Regex.Matches(_Fields, "\\d+");
                var fields = new Field[m.Count];
                for (int i = 0; i < fields.Length; i++) fields[i] = new Field(m[i].Value);
                return fields;
            }
        }

        public PrintForm[] PrintForms
        {
            get
            {
                StringCollection col = Convert.Str2Collection(_PrintForms);
                var frms = new PrintForm[col.Count];
                for (int i = 0; i < frms.Length; i++) frms[i] = new PrintForm(col[i]);
                return frms;
            }
        }

        #region Типы документов - константы

        /// <summary>
        /// просто приложение (не приложение к договору)
        /// </summary>
        public const string _Prilozhenie = "2110";

        /// <summary>
        /// Приложение к договору
        /// </summary>
        public const string _DogovorPrilozhenie = "2324";

        public const string _Soglashenie = "2111";

        /// <summary>
        /// Договор - корневой элемент
        /// </summary>
        public const string _Dogovor = "2039";

        /// <summary>
        /// Договор поставки - Supply contract
        /// </summary>
        public const string _DogovorPostavka = "2300";

        /// <summary>
        /// Договор комиссии - Agreement on commission
        /// </summary>
        public const string _DogovorCommission = "2301";

        /// <summary>
        /// Контракт - Contract
        /// </summary>
        public const string _DogovorKontrakt = "2303";

        /// <summary>
        /// Договор оказания услуг - Agreement on service rendering
        /// </summary>
        public const string _DogovorUslug = "2304";

        /// <summary>
        /// Договор купли-продажи - Contract of sale and purchase
        /// </summary>
        public const string _DogovorKupliProdagi = "2305";

        /// <summary>
        /// Договор аренды - Lease contract
        /// </summary>
        public const string _DogovorArenda = "2306";

        /// <summary>
        /// Договор агентирования - Agent contract
        /// </summary>
        public const string _DogovorAgent = "2307";

        /// <summary>
        /// Договор хранения - Storage contract
        /// </summary>
        public const string _DogovorHraneniya = "2308";

        /// <summary>
        /// Договор транспортной экспедиции - Forwarding contract
        /// </summary>
        public const string _DogovorForwarding = "2309";

        /// <summary>
        /// Договор транспортировки - Conveyance contract
        /// </summary>
        public const string _DogovorTransportirovki = "2310";

        /// <summary>
        /// Договор переработки - Processing contract
        /// </summary>
        public const string _DogovorPererabotka = "2311";

        /// <summary>
        /// Договор займа (ресурсов) - Facility agreement
        /// </summary>
        public const string _DogovorZaimResource = "2312";

        /// <summary>
        /// Договор займа (денежного) - Loan agreement
        /// </summary>
        public const string _DogovorZaim = "2313";

        /// <summary>
        /// Кредитный договор - Contract of credit agreement
        /// </summary>
        public const string _DogovorCredit = "2340";

        /// <summary>
        /// Договор уступки - Concession agreement
        /// </summary>
        public const string _DogovorUstupki = "2341";

        /// <summary>
        /// Договор банковской гарантии - Bank guarantee agreement
        /// </summary>
        public const string _DogovorGuarantee = "2342";

        /// <summary>
        /// Договор перевода долга - Debit transfer contract
        /// </summary>
        public const string _DogovorPerevodaDolga = "2344";

        /// <summary>
        /// Сделка - Deal
        /// </summary>
        public const string _DogovorDeal = "2372";

        /// <summary>
        /// Служебная записка
        /// </summary>
        public const string _SZ = "2218";

        /// <summary>
        /// Служебная записка на рублёвую оплату
        /// </summary>
        public const string _SZ1 = "2294";

        /// <summary>
        /// Служебная записка на рублевую оплату нерезиденту
        /// </summary>
        public const string _SZ2 = "2327";

        /// <summary>
        /// Служебная записка на валютную оплату
        /// </summary>
        public const string _SZ3 = "2295";

        /// <summary>
        /// Служебная записка на оплату налогов
        /// </summary>
        public const string _SZ4 = "2328";

        /// <summary>
        /// Служебная записка на оплату налогов по ЕСН
        /// </summary>
        public const string _SZ5 = "2329";

        /// <summary>
        /// Служебная записка на отгрузку нефтепродуктов
        /// </summary>
        public const string _SZ_OTG = "2296";

        /// <summary>
        /// Служебная записка на реализацию
        /// </summary>
        public const string _SZ_MrisSale = "2347";

        /// <summary>
        /// Служебная записка на транспортировку
        /// </summary>
        public const string _SZ_MrisTransfer = "2348";

        /// <summary>
        /// Служебная записка на заказ ЖД плана
        /// </summary>
        public const string _SZ_ZD_Plan = "2350";

        /// <summary>
        /// Заявление на перевод
        /// </summary>
        public const string _SZRec = "2354";

        /// <summary>
        /// Платежное поручение
        /// </summary>
        public const string _PlatezhnoePoruchenie = "2066";

        /// <summary>
        /// Swift
        /// </summary>
        public const string _Swift = "2259";

        /// <summary>
        /// Выписка
        /// </summary>
        public const string _Vypiska = "2098";

        /// <summary>
        /// Мемориальный ордер
        /// </summary>
        public const string _MemorialnyiOrder = "2339";
        
        /// <summary>
        /// Инвойс
        /// </summary>
        public const string _Invoice = "2071";

        /// <summary>
        /// Инвойс на предоплату
        /// </summary>
        public const string _InvoiceProforma = "2284";

        /// <summary>
        /// Счет на предоплату
        /// </summary>
        public const string _SchetPredoplata = "2283";

        /// <summary>
        /// Счет-фактура
        /// </summary>
        public const string _SchetFaktura = "2070";

        /// <summary>
        /// Акт выполненных работ, услуг
        /// </summary>
        public const string _ActUSL = "2078";

        /// <summary>
        /// Акт приема-передачи - перемещения со склада на склад
        /// </summary>
        public const string _ActPPT = "2297";

        public const string _ActSkladToSklad = "2345";
        public const string _ActVyrabotki = "2090";
        public const string _Reshenie = "2150";

        /// <summary>
        /// акт списния
        /// </summary>
        public const string _AktSpisaniya = "2338";

        /// <summary>
        /// акт списния оборудования
        /// </summary>
        public const string _AktSpisaniyaEq = "2365";

        /// <summary>
        /// акт сверки
        /// </summary>
        public const string _AktSverki = "2077";

        /// <summary>
        /// акт приема к учету основного средства
        /// </summary>
        public const string _AktPriemaOC = "2360";

        /// <summary>
        /// акт слива
        /// </summary>
        public const string _TnkReestr = "-1";

        /// <summary>
        /// акт слива
        /// </summary>
        public const string _PipeIn = "2349";

        /// <summary>
        /// маршрутная телеграмма
        /// </summary>
        public const string _PipeOut = "2159";

        /// <summary>
        /// ЖД реестр
        /// </summary>
        public const string _RWReestr = "2323";

        /// <summary>
        /// ЖД квитанция
        /// </summary>
        public const string _RWKvitanciya = "2140";

        /// <summary>
        /// ЖД накладная
        /// </summary>
        public const string _RWNakladnaya = "2144";

        /// <summary>
        /// Коносамент
        /// </summary>
        public const string _BillOfLading = "2141";

        /// <summary>
        /// Транспортная накладная
        /// </summary>
        public const string _TTNTr = "2367";

        /// <summary>
        /// Товарно-транспортная накладная
        /// </summary>
        public const string _TTN = "2145";

        /// <summary>
        /// Таможенная декларация
        /// </summary>
        public const string _GTD = "2343";

        /// <summary>
        /// Заявка
        /// </summary>
        public const string _ZVK = "2114";

        /// <summary>
        /// Заявка заводу на отгрузку продуктов
        /// </summary>
        public const string _ZVKShipment = "2320";

        /// <summary>
        /// Заявка на жд план
        /// </summary>
        public const string _ZVKZdPlan = "2321";

        /// <summary>
        /// Заявка на покупку
        /// </summary>
        public const string _ZVKBuy = "2299";

        /// <summary>
        /// Отказ
        /// </summary>
        public const string _Response = "2127";

        /// <summary>
        /// Акт сдачи сырья в переработку
        /// </summary>
        public const string _ProcessingAkt1 = "2319";

        /// <summary>
        /// Акт выработки
        /// </summary>
        public const string _ProcessingAkt2 = "2090";

        /// <summary>
        /// Процессинг
        /// </summary>
        public const string _Processing = "2237";

        /// <summary>
        /// Паспорт сделки
        /// </summary>
        public const string _PasportSdelki = "2166";

        /// <summary>
        /// Инструкция по заполнению ЖД накладных
        /// </summary>
        public const string _InstrRW = "2351";

        /// <summary>
        /// Прайс-лист
        /// </summary>
        public const string _PriceList = "2236";

        /// <summary>
        /// Заявление на отпуск
        /// </summary>
        public const string _Holiday = "2353";

        /// <summary>
        /// Ответ
        /// </summary>
        public const string _Answer = "2221";

        /// <summary>
        /// Указание ИТ
        /// </summary>
        public const string _Direction = "2356";

        /// <summary>
        /// Указание о приеме на работу
        /// </summary>
        public const string _DirectionWork = "2357";

        /// <summary>
        /// Приказ
        /// </summary>
        public const string _Order = "2038";

        /// <summary>
        /// Претензия
        /// </summary>
        public const string _Claim = "2176";

        /// <summary>
        /// Жалоба
        /// </summary>
        public const string _Complain = "2112";

        /// <summary>
        /// Служебная записка на Инвойс
        /// </summary>
        public const string _MemoInvoice = "2218";

        /// <summary>
        /// Акт слива
        /// </summary>
        public const string _AktSliva = "2349";

        /// <summary>
        /// Заявка на приобретение
        /// </summary>
        public const string _MTRClaim = "2376";

        #endregion

        public override void Load()
        {
            var dt = new DataTable();
            Env.DBM_DocType.Find(string.Format(SQLQueries.q_ТипыДокументов_ТипДокумента, _ID), dt);
            if (dt.Rows.Count == 1) Populate(dt.Rows[0], DefaultMapping);
            else props["unavailable"] = "1";
        }


        public void LoadFields()
        {
            var dt = new DataTable();
            module.Find(string.Format(SQLQueries.q_ПоляДокументов_ТипДокумента, _ID), dt);

            var col = new StringCollection();
            foreach (DataRow row in dt.Rows)
            {
                var fld = new Field(row["КодПоляДокумента"].ToString());
                fld.Populate(row, Field.DefaultMapping);
                col.Add(fld._ID);
            }
            props["fields"] = Convert.Collection2Str(col);
        }


        public void LoadPrintForms()
        {
            var dt = new DataTable();
            module.Find(string.Format(SQLQueries.q_ПечатныеФормы_ТипДокумента, _ID), dt);

            var col = new StringCollection();
            foreach (DataRow row in dt.Rows)
            {
                var pf = new PrintForm(row["КодПечатнойФормы"].ToString());
                pf.Populate(row, PrintForm.DefaultMapping);
                col.Add(pf._ID);
            }
            props["printForms"] = Convert.Collection2Str(col);
        }


        public override void LoadChildren()
        {
            var dt = new DataTable();
            Env.DBM_DocType.Find(string.Format(SQLQueries.q_ТипыДокументов_НепосредственныеПотомки, _ID), dt);

            var col = new StringCollection();
            foreach (DataRow row in dt.Rows)
            {
                var type = new DocType(row["КодТипаДокумента"].ToString());
                type.Populate(row, DefaultMapping);
                col.Add(type._ID);
            }
            props["children"] = Convert.Collection2Str(col);
        }


        public override void LoadParents()
        {
            var dt = new DataTable();
            Env.DBM_DocType.Find(string.Format(SQLQueries.q_ТипыДокументов_ВсеРодители, _L, _R), dt);

            string s = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                s += " " + dt.Rows[i]["КодТипаДокумента"];
                var parent = new DocType(dt.Rows[i]["КодТипаДокумента"].ToString());
                parent.Populate(dt.Rows[i], DefaultMapping);
            }

            props["parents"] = s;
        }


        public string GetSignText(int signType)
        {
            string _ret = "";
            var dt = new DataTable();
            Env.DBM_DocType.Find(string.Format(
                SQLQueries.q_ТипыДокументов_СообщенияПодписи, _ID, signType), dt);

            if (dt.Rows.Count == 1) _ret = dt.Rows[0][0].ToString();

            return _ret;
        }

        public string GetAllDogovoraTypes()
        {
            const string sql = @"
DECLARE @Types varchar(max) = ''
SET @Types = STUFF(( 
SELECT  ',' + CONVERT(VARCHAR, Child.КодТипаДокумента) 
FROM    ТипыДокументов Parent INNER JOIN
        ТипыДокументов Child ON Parent.L<=Child.L AND Parent.R>=Child.R
WHERE   Parent.КодТипаДокумента = @КодТипаДокумента
FOR XML PATH('')), 1, 1, '')

SELECT  ISNULL(@Types,'') ТипыДоговоров
";
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(sql, Config.Settings.DS_document);
            da.SelectCommand.Parameters.AddWithValue("@КодТипаДокумента", int.Parse(_Dogovor));

            da.Fill(dt);

            return dt.Rows[0]["ТипыДоговоров"].ToString();
        }
    }
}