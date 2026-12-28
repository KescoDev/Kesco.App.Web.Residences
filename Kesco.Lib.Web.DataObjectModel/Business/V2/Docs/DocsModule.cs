using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Xml;
using Kesco.Lib.Log;
using Kesco.Lib.Web.Config;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.DocTypes;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
    public class DocsModule : DBModule
    {
        public DocsModule()
            : this(Settings.DS_document)
        {
        }

        public DocsModule(string connectionString) : base(connectionString)
        {
            DocTypes.Env.DBM_DocType = new DocTypeModule();
        }

        /*
		private DSSchema dsSchema = new DSSchema();
		private DateTime dsSchemaDate = DateTime.MinValue;


		public void RenewDSSchema()
		{
			string sql = @"
SELECT * FROM ТипыДокументов
SELECT * FROM ПоляДокументов
SELECT * FROM ТипыПолей
";
			dsSchema.Clear();
			SqlDataAdapter da = new SqlDataAdapter( sql, ConnectionString );
			da.TableMappings.Add( "Table", "ТипыДокументов" );
			da.TableMappings.Add( "Table1", "ПоляДокументов" );
			da.TableMappings.Add( "Table2", "ТипыПолей" );

			try
			{
				da.Fill( dsSchema );
			}
			catch(Exception ex)
			{
				throw new DetailedException( ex.Message, ex, da.SelectCommand );
			}
		}


		public DSSchema DSSchema
		{
			get
			{
				if( DateTime.Now.Subtract( dsSchemaDate ) > new TimeSpan( 1, 0, 0 ) )
				{
					RenewDSSchema();
					dsSchemaDate = DateTime.Now;
				}
				return dsSchema;
			}
		}
*/

        //last realization in V2.Docs.Doc
        public DataTable GetPersonsByDocID(int docID)
        {
            var dt = new DataTable();
            Find(@"SELECT * FROM Документы.dbo.vwЛицаДокументов (nolock) WHERE КодДокумента=" + docID, dt);
            return dt;
        }

        /*

		public XmlDocument GetDocumentSchema(int typeID)
		{
			XmlDocument schema = new XmlDocument();

			DSDocumentSchema ds = new DSDocumentSchema();
			SqlDataAdapter da = new SqlDataAdapter("",connectionString);

			da.SelectCommand.CommandText="Select * From ТипыПолей";
			Env.Docs.Find(...); //da.Fill(ds.ТипыПолей);

			da.SelectCommand.CommandText="Select * From ТипыДокументов WHERE КодТипаДокумента="+typeID;
			da.Fill(ds.ТипыДокументов);

			da.SelectCommand.CommandText="Select * From ПоляДокументов WHERE КодТипаДокумента="+typeID;
			da.Fill(ds.ПоляДокументов);

			if (ds.ТипыДокументов.Rows.Count!=1) throw new Exception("we");

			schema.AppendChild(schema.CreateElement("Document"));
			schema.DocumentElement.SetAttribute("typeID",ds.ТипыДокументов.Rows[0]["КодТипаДокумента"].ToString());
			schema.DocumentElement.SetAttribute("typeName",(string)ds.ТипыДокументов.Rows[0]["ТипДокумента"]);

			XmlElement el;
			DataView v = new DataView(ds.ПоляДокументов);
			v.Sort="ПорядокПоляДокумента";
			DSDocumentSchema.ПоляДокументовRow row;
			foreach(DataRowView rv in v)
			{
				row=(DSDocumentSchema.ПоляДокументовRow)rv.Row;
				schema.DocumentElement.AppendChild(el=schema.CreateElement("Property"));
				el.SetAttribute("id",row.КодПоляДокумента.ToString());
				el.SetAttribute("name",row.ПолеДокумента);
				el.SetAttribute("colum",row.КолонкаТаблицы);
				//el.SetAttribute("type",(string)row.GetParentRow(ds.Relations["ТипыПолейПоляДокументов"])["ТипПоля"]);

				switch(row.КодТипаПоля)
				{
					case 1:
						SetCtrlAttr(el,"kescoType","string");
						SetCtrlAttr(el,"maxLength",Regex.Match(row.КолонкаТаблицы,@"Text(\d*)_",RegexOptions.IgnoreCase).Groups[1].Value);
						break;
					case 2:
						SetCtrlAttr(el,"kescoType","text");
						SetCtrlAttr(el,"maxLength",Regex.Match(row.КолонкаТаблицы,@"Text(\d*)_",RegexOptions.IgnoreCase).Groups[1].Value);
						break;
					case 5:
						SetCtrlAttr(el,"kescoType","date");
						break;

					case 7:
						SetCtrlAttr(el,"kescoType","int");
						break;
					case 8:
						SetCtrlAttr(el,"kescoType","float");
						SetCtrlAttr(el,"scale",row.ЧислоДесятичныхЗнаков.ToString());
						break;
					case 9:
						SetCtrlAttr(el,"kescoType","flag");
						break;
					case 4:
					case 10:
						SetCtrlAttr(el,"kescoType","list");
						SetCtrlAttr(el,"list",GetListAttribute(row.СтрокаПодключения, row.SQLЗапрос));
						break;
					case 21: //документ основание
						SetCtrlAttr(el,"kescoType","mselect");
						SetCtrlAttr(el,"wsdl","list");
						SetCtrlAttr(el,"funcCaption","GetCaption");
						SetCtrlAttr(el,"paramSearch",row.ПараметрыПоиска);
						SetCtrlAttr(el,"funcCount","Search");
						SetCtrlAttr(el,"url","caption="+row.ЗаголовокФормыПоиска);
						SetCtrlAttr(el,"btnTip",row.ЗаголовокФормыПоиска);

						break;
					case 30:
					case 31:
					case 32:
					case 33:
					case 34:
					case 35:
					case 36:
					case 37:
					case 38:
					case 39:
					case 40:
						SetCtrlAttr(el,"kescoType","select");

						SetCtrlAttr(el,"funcCaption","GetCaption");
						SetCtrlAttr(el,"funcCount","Search");
						SetCtrlAttr(el,"paramSearch",row.ПараметрыПоиска);
						SetCtrlAttr(el,"btnTip",row.ЗаголовокФормыПоиска);

						SetCtrlAttr(el,"url",TranslateURL(row.URLПоиска)+"&title="+row.ЗаголовокФормыПоиска);
						SetCtrlAttr(el,"wsdl",TranslateURL((string)row.GetParentRow(ds.Relations["ТипыПолейПоляДокументов"])["Сервис"]));
						SetCtrlAttr(el,"urlForm",TranslateURL((string)row.GetParentRow(ds.Relations["ТипыПолейПоляДокументов"])["Сущность"]));
						break;

					default:
						SetCtrlAttr(el,"kescoType","label");
						break;
				}
			}

			return schema;
		}
		*/


        public void SetCtrlAttr(XmlElement prop, string name, string value)
        {
            var el = prop.OwnerDocument.CreateElement("CtrlAttr");
            prop.AppendChild(el);
            el.SetAttribute("name", name);
            el.SetAttribute("value", value);
        }

        public void FillТипыДокументовByID(DataTable dt, int id)
        {
            Find("SELECT * FROM ТипыДокументов WHERE КодТипаДокумента=" + id, dt);
        }

        public void FillПоляДокументовByID(DataTable dt, int id)
        {
            Find("SELECT * FROM ПоляДокументов WHERE КодПоляДокумента=" + id, dt);
        }

        public void FillПоляДокументовByКодТипаДокумента(DataTable dt, int docTypeID)
        {
            Find("SELECT * FROM ПоляДокументов WHERE КодТипаДокумента=" + docTypeID + " ORDER BY ПорядокПоляДокумента",
                dt);
        }

        public void FillТипыПолей(DataTable dt)
        {
            Find("SELECT * FROM ТипыПолей", dt);
        }

        public void FillДокументыByID(DataTable dt, int id)
        {
            Find("SELECT * FROM vwДокументы (nolock) WHERE КодДокумента=" + id, dt);
        }

        public void FillДокументыДанныеByID(DataTable dt, int id)
        {
            Find("SELECT * FROM vwДокументыДанные (nolock) WHERE КодДокумента=" + id, dt);
        }

        public void FillЛицаДокументовByКодДокумента(DataTable dt, int docID)
        {
            Find("SELECT * FROM vwЛицаДокументов (nolock) WHERE КодДокумента=" + docID, dt);
        }

        public void FillСвязиДокументовByКодДокументаВытекающего(DataTable dt, int docID)
        {
            Find("SELECT * FROM vwСвязиДокументов (nolock) WHERE КодДокументаВытекающего=" + docID, dt);
        }

        public void FillСвязиДокументовByКодДокументаОснования(DataTable dt, int docID)
        {
            var cmd =
                new SqlCommand(
                    "SELECT * FROM vwСвязиДокументов (nolock) WHERE КодДокументаОснования=@docID AND КодПоляДокумента=@fieldID");
            cmd.Parameters.Add("@docID", docID);
            Find(cmd, dt);
        }

        public void FillПодписиДокументовByIDКодДокумента(DataTable dt, int docID)
        {
            Find(
                "SELECT * FROM ПодписиДокументов (nolock) WHERE КодИзображенияДокумента IS NULL AND КодДокумента=" +
                docID, dt);
        }

        public void FindДокументы(DsoDoc filter, int[] ids, ref int startRecord, ref int maxRecords, DataTable dt)
        {
            Find(filter, ids, ref startRecord, ref maxRecords, dt);
        }

        public void FindДокументы(DsoDoc filter, int[] ids, ref int startRecord, ref int maxRecords)
        {
            Find(filter, ids, ref startRecord, ref maxRecords, null);
        }

        public string GetSigners(string docID)
        {
            var ret = "";
            var m = Regex.Matches(docID, "\\d+");

            if (m.Count == 0) return ret;

            var ids = "";
            for (var i = 0; i < m.Count; i++) ids += (i > 0 ? "," : "") + m[i].Value;

            SqlDataReader r = null;
            var cm = new SqlCommand(@"
SELECT DISTINCT *
FROM (SELECT КодСотрудника
	FROM ПодписиДокументов
	WHERE КодИзображенияДокумента IS NULL AND (КодДокумента IN (" + ids + @"))
UNION
	SELECT КодСотрудникаЗа
	FROM ПодписиДокументов
	WHERE КодИзображенияДокумента IS NULL AND (КодДокумента IN (" + ids + @") AND КодСотрудникаЗа IS NOT NULL)) T
");
            cm.Connection = new SqlConnection(ConnectionString);
            try
            {
                cm.Connection.Open();
                r = cm.ExecuteReader();
                while (r.Read()) ret += r.GetInt32(0) + ",";
            }
            finally
            {
                if (r != null) r.Close();
                cm.Connection.Close();
            }
            return ret;
        }

        public XmlDocument FindБазисыПоставокНП(string searchText, string searchParams, ref int index, ref int count)
        {
            SqlDataReader r = null;
            var cm = new SqlCommand();
            var i = 0;
            var n = 0;
            var sql = @"
SET @searchText = RTRIM(LTRIM(Инвентаризация.dbo.fn_ReplaceKeySymbols(Инвентаризация.dbo.fn_SplitWords(@searchText))))
WHILE CHARINDEX('  ',@searchText) > 0 SET @searchText = REPLACE(@searchText,'  ',' ')
SET @searchText='%' + REPLACE(@searchText,' ','% ') + '%'
SELECT * FROM Документы.dbo.БазисыПоставокНП WHERE Название LIKE @searchText ORDER BY Название ";

            var doc = new XmlDocument();
            XmlElement el;

            doc.AppendChild(doc.CreateElement("SearchResult"));
            doc.DocumentElement.SetAttribute("count", count.ToString());
            doc.DocumentElement.SetAttribute("searchText", searchText);
            doc.DocumentElement.SetAttribute("searchParams", searchParams);

            doc.DocumentElement.SetAttribute("showColumnNames", "false");
            doc.DocumentElement.SetAttribute("showAdvancedSearchRow", "false");

            doc.DocumentElement.AppendChild(el = doc.CreateElement("Column"));
            el.SetAttribute("name", "Name"); //имя атрибута эл-та Row
            el.SetAttribute("caption", "БазисПоставкиНП");

            try
            {
                cm.CommandText = sql;
                cm.Connection = new SqlConnection(ConnectionString);
                cm.Parameters.Add("@searchText", searchText);
                cm.Connection.Open();
                r = cm.ExecuteReader();

                if (!r.HasRows)
                {
                    if (r != null) r.Close();
                    cm.Parameters.Clear();
                    cm.Parameters.Add("@searchText", "");
                    r = cm.ExecuteReader();
                }

                while (r.Read())
                {
                    if (index <= i && n < count)
                    {
                        doc.DocumentElement.AppendChild(el = doc.CreateElement("Row"));
                        el.SetAttribute("ID", r["КодБазисаПоставкиНП"].ToString());
                        el.SetAttribute("Name", r["Название"].ToString());
                        n++;
                    }
                    i++;
                }
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (r != null) r.Close();
                if (cm.Connection.State == ConnectionState.Open) cm.Connection.Close();
            }

            return doc;
        }

        public XmlDocument FindВидыТранспорта(string searchText, string searchParams, ref int index, ref int count)
        {
            SqlDataReader r = null;
            var cm = new SqlCommand();
            var i = 0;
            var n = 0;
            var sql = @"
SET @searchText = RTRIM(LTRIM(Инвентаризация.dbo.fn_ReplaceKeySymbols(Инвентаризация.dbo.fn_SplitWords(@searchText))))
WHILE CHARINDEX('  ',@searchText) > 0 SET @searchText = REPLACE(@searchText,'  ',' ')
SET @searchText='%' + REPLACE(@searchText,' ','% ') + '%'
SELECT * FROM Документы.dbo.ВидыТранспорта WHERE ВидТранспорта LIKE @searchText ORDER BY ВидТранспорта ";

            var doc = new XmlDocument();
            XmlElement el;

            doc.AppendChild(doc.CreateElement("SearchResult"));
            doc.DocumentElement.SetAttribute("count", count.ToString());
            doc.DocumentElement.SetAttribute("searchText", searchText);
            doc.DocumentElement.SetAttribute("searchParams", searchParams);

            doc.DocumentElement.SetAttribute("showColumnNames", "false");
            doc.DocumentElement.SetAttribute("showAdvancedSearchRow", "false");

            doc.DocumentElement.AppendChild(el = doc.CreateElement("Column"));
            el.SetAttribute("name", "Name"); //имя атрибута эл-та Row
            el.SetAttribute("caption", "ВидыТранспорта");

            try
            {
                cm.CommandText = sql;
                cm.Connection = new SqlConnection(ConnectionString);
                cm.Parameters.Add("@searchText", searchText);
                cm.Connection.Open();
                r = cm.ExecuteReader();
                if (!r.HasRows)
                {
                    if (r != null) r.Close();
                    cm.Parameters.Clear();
                    cm.Parameters.Add("@searchText", "");
                    r = cm.ExecuteReader();
                }

                while (r.Read())
                {
                    if (index <= i && n < count)
                    {
                        doc.DocumentElement.AppendChild(el = doc.CreateElement("Row"));
                        el.SetAttribute("ID", r["КодВидаТранспорта"].ToString());
                        el.SetAttribute("Name", r["ВидТранспорта"].ToString());
                        n++;
                    }
                    i++;
                }
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (r != null) r.Close();
                if (cm.Connection.State == ConnectionState.Open) cm.Connection.Close();
            }

            return doc;
        }

        protected override void Init()
        {
            base.Init();

            parameters.Add("resource_srv", Settings.resource_srv);
            parameters.Add("resource_form", Settings.resource_form);
            parameters.Add("resource_search", Settings.resource_search);
            parameters.Add("shipment_search", Settings.shipment_search);
            parameters.Add("shipment_form", Settings.shipment_form);
            parameters.Add("delivery_form", Settings.delivery_form);
            parameters.Add("delivery_search", Settings.delivery_search);
        }

        #region Экспорт данных из Бизнеса

        private DataTable GetSchet(int кодСчета, string cnString)
        {
            //получить данные по счету
            var dtSC = new DataTable("Schet");
            var cn0 = new SqlConnection(Settings.DS_person);
            SqlDataAdapter da = null;
            try
            {
                da = new SqlDataAdapter(string.Format(@"
SELECT	 SC.КодСчета, SC.КодПродавца, SC.ПродавецТекст, ISNULL(SC.ИННПродавца, '') AS ИННПродавца, ISNULL(SC.КПППродавца, '')
	AS КПППродавца, ISNULL(SC.АдресПродавца, '') AS АдресПродавца, ISNULL(SC.КонтактыПродавца, '') AS КонтактыПродавца,
	SC.КодПокупателя, SC.ПокупательТекст, ISNULL(SC.ИННПокупателя, '') AS ИННПокупателя, ISNULL(SC.КПППокупателя, '') AS КПППокупателя,
	ISNULL(SC.АдресПокупателя, '') AS АдресПокупателя, ISNULL(SC.КонтактыПокупателя, '') AS КонтактыПокупателя, SC.КодПриложения,
	ISNULL(SC.ДоговорТекст, '') AS ДоговорТекст, SC.НомерСчета, SC.ДатаСчета, SC.ДатаПроводки, SC.ПорядокВГоду, SC.АвтоНомер,
	SC.КодВалюты, ISNULL(CONVERT(varchar, SC.Описание), '') AS Описание, ISNULL(SC.ПодписьПродавца, '') AS ПодписьПродавца,
	ISNULL(SC.ПодписьБухгалтераПродавца, '') AS ПодписьБухгалтераПродавца, лПР.ОКПО AS ОКПОПродавца,
	лПок.ОКПО AS ОКПОПокупателя,S.КодСотрудника
FROM dbo.Счета_tbl SC
	INNER JOIN {0}.Справочники.dbo.vwЛица лПР ON SC.КодПродавца = лПР.КодЛица
	INNER JOIN {0}.Справочники.dbo.vwЛица лПок ON SC.КодПокупателя = лПок.КодЛица
	LEFT OUTER JOIN Инвентаризация.dbo.Сотрудники S ON SC.Изменил = S.GUID
WHERE КодСчета=@КодСчета", cn0.DataSource), cnString);
                da.SelectCommand.Parameters.Add("@КодСчета", кодСчета);
                da.Fill(dtSC);
                if (dtSC.Rows.Count != 1)
                    throw new Exception(string.Format("Счет-фактура с кодом {0} не найден.", кодСчета));
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, da.SelectCommand);
            }
            return dtSC;
        }


        private DataTable GetShipment(int кодОтгрузки, string cnString)
        {
            var dtSH = new DataTable("Shipment");
            SqlDataAdapter da = null;
            try
            {
                da = new SqlDataAdapter(@"
SELECT	 dbo.Отгрузки_tbl.КодОтгрузки, dbo.Отгрузки_tbl.НомерОтгрузки, dbo.Отгрузки_tbl.ДатаОтгрузки,
	ISNULL(S.КодСотрудника, 0) AS КодСотрудника
FROM dbo.Отгрузки_tbl
	LEFT OUTER JOIN Инвентаризация.dbo.Сотрудники S ON dbo.Отгрузки_tbl.Изменил = S.GUID
WHERE КодОтгрузки=@КодОтгрузки", cnString);
                da.SelectCommand.Parameters.Add("@КодОтгрузки", кодОтгрузки);
                da.Fill(dtSH);
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, da.SelectCommand);
            }
            if (dtSH.Rows.Count != 1)
                throw new Exception(string.Format("Отгрузка с кодом {0} не найдена.", кодОтгрузки));

            return dtSH;
        }


        private DataTable GetSCPosEmptyP(int кодСчета, string cnString)
        {
            var dtSCPosEmptyP = new DataTable("SchetPositionEmptyP");
            SqlDataAdapter da = null;
            try
            {
                da = new SqlDataAdapter(@"
SELECT	 ПС.КодПозиции, ПС.КодСчета, ПС.КодРесурса, ПС.РесурсТекст, ПС.Единица, ГО.КодОрганизации AS ГОЛицо, ПС.СтанцияГОТекст AS ГОТекст,
	ГП.КодОрганизации AS ГПЛицо, ПС.СтанцияГПТекст AS ГПТекст, ПС.КодСтраныПроисхождения, ПС.НомерГТД, ПС.ВключаяТранспорт,
	ISNULL(ПС.Количество, 0) AS Количество, ISNULL(ПС.Цена, 0) AS Цена, ISNULL(ПС.Сумма, 0) AS Сумма, ISNULL(ПС.НДС, 0) AS НДС, ISNULL(ПС.Акциз, 0) AS Акциз,
	ISNULL(ПС.СтавкаНДС, 0) AS СтавкаНДС, ISNULL(ПС.Всего, 0) AS Всего, ПС.ПорядокВОтгрузке, ПС.ПорядокВСчете
FROM dbo.ПозицииСчетов ПС
	INNER JOIN dbo.vwРесурсыТовары Т ON ПС.КодРесурса = Т.КодРесурса
	LEFT OUTER JOIN dbo.СтанцииЖДпредприятия ГП ON ПС.КодСтанцииГП = ГП.КодСтанцииЖДпредприятия
	LEFT OUTER JOIN dbo.СтанцииЖДпредприятия ГО ON ПС.КодСтанцииГО = ГО.КодСтанцииЖДпредприятия
WHERE (ПС.КодСчета = @КодСчета) AND (ПС.КодПОтгрузки IS NULL) AND (ПС.КодТарифа IS NULL)", cnString);
                da.SelectCommand.Parameters.Add("@КодСчета", кодСчета);
                da.Fill(dtSCPosEmptyP);
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, da.SelectCommand);
            }
            return dtSCPosEmptyP;
        }


        private DataTable GetSCPosP(int кодСчета, int кодОтгрузки, string cnString)
        {
            var cn0 = new SqlConnection(Settings.DS_person);
            var dtSCPosP = new DataTable("SchetPositionProduct");
            SqlDataAdapter da = null;
            try
            {
                //продукты в счете с отгрузкой
                da = new SqlDataAdapter(string.Format(@"
SELECT	 ПС.КодПозиции, ПС.КодСчета, ПС.КодРесурса, ПС.РесурсТекст, ПС.Единица, ГО.КодОрганизации AS ГОЛицо, ПС.СтанцияГОТекст AS ГОТекст,
	ГП.КодОрганизации AS ГПЛицо, ПС.СтанцияГПТекст AS ГПТекст, ПС.КодСтраныПроисхождения, ПС.НомерГТД, ПС.ВключаяТранспорт,
	ISNULL(ПС.Количество, 0) AS Количество, ISNULL(ПС.Цена, 0) AS Цена, ISNULL(ПС.Сумма, 0) AS Сумма, ISNULL(ПС.НДС, 0) AS НДС,
	ISNULL(ПС.Акциз, 0) AS Акциз, ISNULL(ПС.СтавкаНДС, 0) AS СтавкаНДС, ISNULL(ПС.Всего, 0) AS Всего, ПС.ПорядокВОтгрузке,
	ПС.ПорядокВСчете, лГО.ОКПО AS ОКПОГО, лГП.ОКПО AS ОКПОГП
FROM dbo.ПозицииСчетов ПС
	INNER JOIN dbo.vwРесурсыТовары Т ON ПС.КодРесурса = Т.КодРесурса
	INNER JOIN dbo.ПозицииОтгрузок ПО ON ПС.КодПОтгрузки = ПО.КодПозиции
	LEFT OUTER JOIN {0}.Справочники.dbo.vwЛица лГП
	RIGHT OUTER JOIN dbo.СтанцииЖДпредприятия ГП ON лГП.КодЛица = ГП.КодОрганизации ON ПС.КодСтанцииГП = ГП.КодСтанцииЖДпредприятия
	LEFT OUTER JOIN {0}.Справочники.dbo.vwЛица лГО
	RIGHT OUTER JOIN dbo.СтанцииЖДпредприятия ГО ON лГО.КодЛица = ГО.КодОрганизации ON ПС.КодСтанцииГО = ГО.КодСтанцииЖДпредприятия
WHERE (ПС.КодСчета = @КодСчета) AND (ПО.КодОтгрузки = @КодОтгрузки)", cn0.DataSource), cnString);
                da.SelectCommand.Parameters.Add("@КодСчета", кодСчета);
                da.SelectCommand.Parameters.Add("@КодОтгрузки", кодОтгрузки);
                da.Fill(dtSCPosP);
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, da.SelectCommand);
            }
            return dtSCPosP;
        }


        private DataTable GetSCPosEmptyT(int кодСчета, string cnString)
        {
            var dtSCPosEmptyT = new DataTable("SchetPositionEmptyT");
            SqlDataAdapter da = null;
            try
            {
                da = new SqlDataAdapter(@"
SELECT	 ПС.КодПозиции, ПС.КодСчета, ПС.КодРесурса, ПС.РесурсТекст, ПС.Единица, ГО.КодОрганизации AS ГОЛицо, ПС.СтанцияГОТекст AS ГОТекст,
	ГП.КодОрганизации AS ГПЛицо, ПС.СтанцияГПТекст AS ГПТекст, ПС.КодСтраныПроисхождения, ПС.НомерГТД, ISNULL(ПС.Цена, 0) AS Цена, ПС.ВключаяТранспорт,
	ISNULL(ПС.Количество, 0) AS Количество, ISNULL(ПС.Сумма, 0) AS Сумма, ISNULL(ПС.НДС, 0) AS НДС, ISNULL(ПС.Акциз, 0) AS Акциз,
	ISNULL(ПС.СтавкаНДС, 0) AS СтавкаНДС, ISNULL(ПС.Всего, 0) AS Всего, ПС.ПорядокВОтгрузке, ПС.ПорядокВСчете
FROM dbo.ПозицииСчетов ПС
	INNER JOIN dbo.vwРесурсыУслуги У ON ПС.КодРесурса = У.КодРесурса
	LEFT OUTER JOIN dbo.СтанцииЖДпредприятия ГП ON ПС.КодСтанцииГП = ГП.КодСтанцииЖДпредприятия
	LEFT OUTER JOIN dbo.СтанцииЖДпредприятия ГО ON ПС.КодСтанцииГО = ГО.КодСтанцииЖДпредприятия
WHERE (ПС.КодСчета = @КодСчета) AND (ПС.КодПОтгрузки IS NULL) AND (ПС.КодТарифа IS NULL)", cnString);
                da.SelectCommand.Parameters.Add("@КодСчета", кодСчета);
                da.Fill(dtSCPosEmptyT);
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, da.SelectCommand);
            }
            return dtSCPosEmptyT;
        }


        private DataTable GetSCPosT(int кодСчета, int кодОтгрузки, string cnString)
        {
            var dtSCPosT = new DataTable("SchetPositionTransport");
            SqlDataAdapter da = null;
            try
            {
                //услуги в счете с отгрузкой
                da = new SqlDataAdapter(@"
SELECT	 ПС.КодПозиции, ПС.КодСчета, ПС.КодРесурса, ПС.РесурсТекст, ПС.Единица, ГО.КодОрганизации AS ГОЛицо, ПС.СтанцияГОТекст AS ГОТекст,
	ГП.КодОрганизации AS ГПЛицо, ПС.СтанцияГПТекст AS ГПТекст, ПС.КодСтраныПроисхождения, ПС.НомерГТД, ПС.ВключаяТранспорт,
	ISNULL(ПС.Количество, 0) AS Количество, ISNULL(ПС.Цена, 0) AS Цена, ISNULL(ПС.Сумма, 0) AS Сумма, ISNULL(ПС.НДС, 0) AS НДС, ISNULL(ПС.Акциз, 0) AS Акциз,
	ISNULL(ПС.СтавкаНДС, 0) AS СтавкаНДС, ISNULL(ПС.Всего, 0) AS Всего, ПС.ПорядокВОтгрузке, ПС.ПорядокВСчете
FROM dbo.ПозицииСчетов ПС
	INNER JOIN dbo.vwРесурсыУслуги У ON ПС.КодРесурса = У.КодРесурса
	INNER JOIN dbo.Тарифы Т ON ПС.КодТарифа = Т.КодТР
	LEFT OUTER JOIN dbo.СтанцииЖДпредприятия ГП ON ПС.КодСтанцииГП = ГП.КодСтанцииЖДпредприятия
	LEFT OUTER JOIN dbo.СтанцииЖДпредприятия ГО ON ПС.КодСтанцииГО = ГО.КодСтанцииЖДпредприятия
WHERE (ПС.КодСчета = @КодСчета) AND (Т.КодОтгрузки = @КодОтгрузки)", cnString);
                da.SelectCommand.Parameters.Add("@КодСчета", кодСчета);
                da.SelectCommand.Parameters.Add("@КодОтгрузки", кодОтгрузки);
                da.Fill(dtSCPosT);
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, da.SelectCommand);
            }
            return dtSCPosT;
        }


        public void ExportData(int кодОтгрузкиСчета)
        {
            SqlDataAdapter da = null;
            var dtSHSC = new DataTable("ShipmentSchet");
            var dtSHSC_Proc = new DataTable("ShipmentSchetProc");

            var dtSH = new DataTable();
            var dtSC = new DataTable();
            var dtSCPosEmptyP = new DataTable();
            var dtSCPosP = new DataTable();
            var dtSCPosEmptyT = new DataTable();
            var dtSCPosT = new DataTable();

            var cnString = Settings.DS_Biznes;

            int кодСчета;
            int кодОтгрузки;
            int кодДокументаОтгрузки;
            int кодДокументаСчета;
            int кодСкладаПродавца;
            int кодСкладаПокупателя;
            int кодВидаТранспорта;

            //получить запись с начальными данными для экспорта
            try
            {
                da =
                    new SqlDataAdapter(
                        "SELECT * FROM Бизнес.dbo._ОтгрузкиСчета WHERE КодОтгрузкиСчета=@КодОтгрузкиСчета", cnString);
                da.SelectCommand.Parameters.Add("@КодОтгрузкиСчета", кодОтгрузкиСчета);
                da.Fill(dtSHSC);
                if (dtSHSC.Rows.Count != 1)
                    throw new Exception(string.Format("Запись с кодом {0} не найдена.", кодОтгрузкиСчета));
                кодСчета = (dtSHSC.Rows[0]["КодСчета"].Equals(DBNull.Value) ? -1 : (int) dtSHSC.Rows[0]["КодСчета"]);
                кодОтгрузки = (dtSHSC.Rows[0]["КодОтгрузки"].Equals(DBNull.Value)
                    ? -1
                    : (int) dtSHSC.Rows[0]["КодОтгрузки"]);
                кодДокументаОтгрузки = (dtSHSC.Rows[0]["КодДокументаОтгрузки"].Equals(DBNull.Value)
                    ? -1
                    : (int) dtSHSC.Rows[0]["КодДокументаОтгрузки"]);
                кодДокументаСчета = (dtSHSC.Rows[0]["КодДокументаСчета"].Equals(DBNull.Value)
                    ? -1
                    : (int) dtSHSC.Rows[0]["КодДокументаСчета"]);
                кодСкладаПродавца = (dtSHSC.Rows[0]["КодСкладаПродавца"].Equals(DBNull.Value)
                    ? -1
                    : (int) dtSHSC.Rows[0]["КодСкладаПродавца"]);
                кодСкладаПокупателя = (dtSHSC.Rows[0]["КодСкладаПокупателя"].Equals(DBNull.Value)
                    ? -1
                    : (int) dtSHSC.Rows[0]["КодСкладаПокупателя"]);
                кодВидаТранспорта = (dtSHSC.Rows[0]["кодВидаТранспорта"].Equals(DBNull.Value)
                    ? -1
                    : (int) dtSHSC.Rows[0]["кодВидаТранспорта"]);

                da =
                    new SqlDataAdapter(
                        "SELECT * FROM Бизнес.dbo._ОтгрузкиСчета_Процессинги WHERE КодОтгрузкиСчета=@КодОтгрузкиСчета",
                        cnString);
                da.SelectCommand.Parameters.Add("@КодОтгрузкиСчета", кодОтгрузкиСчета);
                da.Fill(dtSHSC_Proc);
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, da.SelectCommand);
            }

            dtSC = GetSchet(кодСчета, cnString);

            if (кодОтгрузки != -1)
            {
                dtSH = GetShipment(кодОтгрузки, cnString);
                dtSCPosP = GetSCPosP(кодСчета, кодОтгрузки, cnString);
                dtSCPosT = GetSCPosT(кодСчета, кодОтгрузки, cnString);
            }

            dtSCPosEmptyP = GetSCPosEmptyP(кодСчета, cnString);
            dtSCPosEmptyT = GetSCPosEmptyT(кодСчета, cnString);

            //Начинаем создавать документы

            SqlConnection cnn = null;
            SqlTransaction tran = null;
            //Context cntx=new Context();
            try
            {
                cnn = new SqlConnection(Settings.DS_document);
                cnn.Open();
                tran = cnn.BeginTransaction(IsolationLevel.ReadCommitted);

                var кодТовара = -1;

                if ((кодДокументаСчета + кодДокументаОтгрузки) > -1)
                    throw new Exception("Документы уже экспортированы в архив.");
                if ((dtSCPosP.Rows.Count > 0 || dtSCPosT.Rows.Count > 0) &&
                    (dtSCPosEmptyP.Rows.Count > 0 || dtSCPosEmptyT.Rows.Count > 0))
                    throw new Exception("Данный счет перенести не представляется возможным.");

                //создаем счет-фактуру или получаем существующий код
                Insert_СчетФактура(dtSC, кодСчета, cnString, cnn, tran, ref кодДокументаСчета);
                Insert_ТоварноТранспортнаяНакладная(dtSC, dtSH, dtSCPosP, dtSCPosEmptyP, dtSCPosT, dtSCPosEmptyT,
                    кодСкладаПродавца, кодСкладаПокупателя, кодВидаТранспорта, cnn, tran, ref кодДокументаОтгрузки);

                Insert_Товары(кодДокументаОтгрузки, кодДокументаСчета, кодОтгрузки, dtSHSC_Proc, dtSCPosP, dtSCPosEmptyP,
                    cnn, tran, cnString, ref кодТовара);
                Insert_Транспорт(кодДокументаОтгрузки, кодДокументаСчета, кодТовара, dtSHSC_Proc, dtSCPosT,
                    dtSCPosEmptyT, cnn, tran);

                //проставляем кодДокументаОтгрузки,кодДокументаСчета в исходную таблицу
                UpdateSource(кодОтгрузкиСчета, кодДокументаОтгрузки, кодДокументаСчета, cnString);
                tran.Commit();
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open) cnn.Close();
            }
        }


        private void UpdateSource(int кодОтгрузкиСчета, int кодДокументаОтгрузки, int кодДокументаСчета, string cnString)
        {
            var cm = new SqlCommand(@"
UPDATE Бизнес.dbo._ОтгрузкиСчета
SET кодДокументаОтгрузки=@кодДокументаОтгрузки,
	кодДокументаСчета=@кодДокументаСчета
WHERE КодОтгрузкиСчета=@КодОтгрузкиСчета
");
            var cnn = new SqlConnection(cnString);

            try
            {
                cm.Parameters.Add("@КодОтгрузкиСчета", кодОтгрузкиСчета);
                cm.Parameters.Add("@КодДокументаОтгрузки",
                    (кодДокументаОтгрузки == -1) ? DBNull.Value : (object) кодДокументаОтгрузки);
                cm.Parameters.Add("@КодДокументаСчета",
                    (кодДокументаСчета == -1) ? DBNull.Value : (object) кодДокументаСчета);
                cnn.Open();
                cm.Connection = cnn;
                cm.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, cm);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open) cnn.Close();
            }
        }


        private void GetDataBySZ(int кодОтгрузки, ref int кодПродавца, ref int кодПокупателя, ref int кодДоговораПК,
            string cnString)
        {
            кодПокупателя = -1;
            кодДоговораПК = -1;

            var dt = new DataTable("SZ");
            var da = new SqlDataAdapter(@"
SELECT	 TOP 1 Z.КодЗаказчика AS КодПокупателя, Z.КодИсполнителя AS КодПродавца, Z.КодПриложения AS КодДоговора
FROM dbo.ОтгрузкиОснования O
	INNER JOIN dbo.ПозицииОтгрузок P ON O.КодПОтгрузки = P.КодПозиции
	INNER JOIN dbo.ПозицииЗаказов PZ ON O.КодПВхЗаказа = PZ.КодПозиции
	INNER JOIN dbo.Заказы Z ON PZ.КодЗаказа = Z.КодЗаказа
WHERE (P.КодОтгрузки = @КодОтгрузки)", cnString);
            da.SelectCommand.Parameters.Add("@КодОтгрузки", кодОтгрузки);
            try
            {
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, da.SelectCommand);
            }

            if (dt.Rows.Count != 1) return;
            кодПокупателя = (dt.Rows[0]["КодПокупателя"].Equals(DBNull.Value) ? -1 : (int) dt.Rows[0]["КодПокупателя"]);
            кодПродавца = (dt.Rows[0]["КодПродавца"].Equals(DBNull.Value) ? -1 : (int) dt.Rows[0]["КодПродавца"]);
            кодДоговораПК = (dt.Rows[0]["КодДоговора"].Equals(DBNull.Value) ? -1 : (int) dt.Rows[0]["КодДоговора"]);
        }


        private void MakeLinkDoc(SqlConnection cnn, SqlTransaction tran, int parentID, int childID, int fieldID)
        {
            var cm = new SqlCommand("sp_MakeDocsLink");
            cm.CommandType = CommandType.StoredProcedure;
            cm.Connection = cnn;
            cm.Transaction = tran;

            cm.Parameters.Add("@ParentDocID", parentID);
            cm.Parameters.Add("@ChildDocID", childID);
            cm.Parameters.Add("@FildID", fieldID);
            cm.ExecuteNonQuery();
        }


        private void Insert_СчетФактура(DataTable dtSC, int кодСчета, string cnString, SqlConnection cnn,
            SqlTransaction tran, ref int кодДокументаСчета)
        {
            var dt = new DataTable("ExistScheta");
            var da = new SqlDataAdapter(@"
SELECT TOP 1 КодДокументаСчета FROM Бизнес.dbo._ОтгрузкиСчета
WHERE КодСчета=@КодСчета AND КодДокументаСчета IS NOT NULL
", cnString);
            da.SelectCommand.Parameters.Add("@КодСчета", кодСчета);

            try
            {
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new DetailedException(ex.Message, ex, da.SelectCommand);
            }

            if (dt.Rows.Count == 1)
            {
                кодДокументаСчета = int.Parse(dt.Rows[0][0].ToString());
                return;
            }

            var cm = new SqlCommand();
            cm.CommandType = CommandType.StoredProcedure;
            cm.CommandText = "sp_ДокументыДанные_Ins";
            cm.Connection = cnn;
            cm.Transaction = tran;

            cm.Parameters.Add("@КодТипаДокумента", 2070);
            cm.Parameters.Add("@НомерДокумента", dtSC.Rows[0]["НомерСчета"]);
            cm.Parameters.Add("@ДатаДокумента", dtSC.Rows[0]["ДатаСчета"]);

            cm.Parameters.Add("@Flag1", dtSC.Rows[0]["АвтоНомер"]);
            cm.Parameters.Add("@КодЛица1", dtSC.Rows[0]["КодПродавца"]);
            cm.Parameters.Add("@Text300_1", dtSC.Rows[0]["ПродавецТекст"]);
            cm.Parameters.Add("@Text50_1", dtSC.Rows[0]["ИННПродавца"]);
            cm.Parameters.Add("@Text50_2", dtSC.Rows[0]["КПППродавца"]);
            cm.Parameters.Add("@Text300_2", dtSC.Rows[0]["АдресПродавца"]);
            cm.Parameters.Add("@Text300_3", dtSC.Rows[0]["КонтактыПродавца"]);

            cm.Parameters.Add("@КодЛица2", dtSC.Rows[0]["КодПокупателя"]);
            cm.Parameters.Add("@Text300_4", dtSC.Rows[0]["ПокупательТекст"]);
            cm.Parameters.Add("@Text50_3", dtSC.Rows[0]["ИННПокупателя"]);
            cm.Parameters.Add("@Text50_4", dtSC.Rows[0]["КПППокупателя"]);
            cm.Parameters.Add("@Text300_5", dtSC.Rows[0]["АдресПокупателя"]);
            cm.Parameters.Add("@Text300_6", dtSC.Rows[0]["КонтактыПокупателя"]);
            cm.Parameters.Add("@Text100_5", dtSC.Rows[0]["ДоговорТекст"]);

            cm.Parameters.Add("@Дата2", dtSC.Rows[0]["ДатаПроводки"]);
            cm.Parameters.Add("@Int1", dtSC.Rows[0]["ПорядокВГоду"]);
            cm.Parameters.Add("@КодРесурса1", dtSC.Rows[0]["КодВалюты"]);
            cm.Parameters.Add("@КодСотрудника1", dtSC.Rows[0]["КодСотрудника"]);

            cm.Parameters.Add("@Text1000_1", dtSC.Rows[0]["Описание"]);
            cm.Parameters.Add("@Text100_2", dtSC.Rows[0]["ПодписьПродавца"]);
            cm.Parameters.Add("@Text100_3", dtSC.Rows[0]["ПодписьБухгалтераПродавца"]);

            cm.Parameters.Add("@КодДокумента", SqlDbType.Int, 4);
            cm.Parameters["@КодДокумента"].Direction = ParameterDirection.InputOutput;

            cm.ExecuteNonQuery();
            if (cm.Parameters["@КодДокумента"].Value.Equals(DBNull.Value))
            {
                throw new Exception("Ошибка при создании документа счета.");
            }

            кодДокументаСчета = (int) cm.Parameters["@КодДокумента"].Value;

            //создать связь с договором
            if (!dtSC.Rows[0]["КодПриложения"].Equals(DBNull.Value))
                MakeLinkDoc(cnn, tran, (int) dtSC.Rows[0]["КодПриложения"], кодДокументаСчета, 442);
        }


        private void Insert_ТоварноТранспортнаяНакладная(DataTable dtSC, DataTable dtSH, DataTable dtSCPosP,
            DataTable dtSCPosEmptyP, DataTable dtSCPosT, DataTable dtSCPosEmptyT, int кодСкладаПродавца,
            int кодСкладаПокупателя, int кодВидаТранспорта, SqlConnection cnn, SqlTransaction tran,
            ref int кодДокументаОтгрузки)
        {
            var датаДокумента = dtSC.Rows[0]["ДатаСчета"];

            if (dtSH.Rows.Count == 1) датаДокумента = dtSH.Rows[0]["ДатаОтгрузки"];

            var cm = new SqlCommand();
            cm.CommandType = CommandType.StoredProcedure;
            cm.CommandText = "sp_ДокументыДанные_Ins";
            cm.Connection = cnn;
            cm.Transaction = tran;

            cm.Parameters.Add("@КодТипаДокумента", 2145);
            cm.Parameters.Add("@НомерДокумента", dtSC.Rows[0]["НомерСчета"]);
            cm.Parameters.Add("@ДатаДокумента", датаДокумента);

            cm.Parameters.Add("@КодЛица1", dtSC.Rows[0]["КодПродавца"]);
            cm.Parameters.Add("@Text300_3", dtSC.Rows[0]["ПродавецТекст"]);
            cm.Parameters.Add("@Text50_1", dtSC.Rows[0]["ОКПОПродавца"]);

            cm.Parameters.Add("@КодЛица2", dtSC.Rows[0]["КодПокупателя"]);
            cm.Parameters.Add("@Text300_4", dtSC.Rows[0]["ПокупательТекст"]);
            cm.Parameters.Add("@Text50_2", dtSC.Rows[0]["ОКПОПокупателя"]);

            cm.Parameters.Add("@КодСклада1", (кодСкладаПродавца == -1) ? DBNull.Value : (object) кодСкладаПродавца);
            cm.Parameters.Add("@КодСклада2", (кодСкладаПокупателя == -1) ? DBNull.Value : (object) кодСкладаПокупателя);

            if (dtSCPosP.Rows.Count > 0)
            {
                cm.Parameters.Add("@КодЛица3", dtSCPosP.Rows[0]["ГОЛицо"]);
                cm.Parameters.Add("@Text50_3", dtSCPosP.Rows[0]["ОКПОГО"]);
                cm.Parameters.Add("@Text300_1", dtSCPosP.Rows[0]["ГОТекст"]);

                cm.Parameters.Add("@КодЛица4", dtSCPosP.Rows[0]["ГПЛицо"]);
                cm.Parameters.Add("@Text300_2", dtSCPosP.Rows[0]["ГПТекст"]);
                cm.Parameters.Add("@Text50_4", dtSCPosP.Rows[0]["ОКПОГП"]);
            }
            else if (dtSCPosEmptyP.Rows.Count > 0)
            {
                cm.Parameters.Add("@КодЛица3", dtSCPosEmptyP.Rows[0]["ГОЛицо"]);
                cm.Parameters.Add("@Text300_1", dtSCPosEmptyP.Rows[0]["ГОТекст"]);
                cm.Parameters.Add("@КодЛица4", dtSCPosEmptyP.Rows[0]["ГПЛицо"]);
                cm.Parameters.Add("@Text300_2", dtSCPosEmptyP.Rows[0]["ГПТекст"]);
            }
            else if (dtSCPosT.Rows.Count > 0)
            {
                cm.Parameters.Add("@КодЛица3", dtSCPosT.Rows[0]["ГОЛицо"]);
                cm.Parameters.Add("@Text300_1", dtSCPosT.Rows[0]["ГОТекст"]);
                cm.Parameters.Add("@КодЛица4", dtSCPosT.Rows[0]["ГПЛицо"]);
                cm.Parameters.Add("@Text300_2", dtSCPosT.Rows[0]["ГПТекст"]);
            }
            else if (dtSCPosEmptyT.Rows.Count > 0)
            {
                cm.Parameters.Add("@КодЛица3", dtSCPosEmptyT.Rows[0]["ГОЛицо"]);
                cm.Parameters.Add("@Text300_1", dtSCPosEmptyT.Rows[0]["ГОТекст"]);
                cm.Parameters.Add("@КодЛица4", dtSCPosEmptyT.Rows[0]["ГПЛицо"]);
                cm.Parameters.Add("@Text300_2", dtSCPosEmptyT.Rows[0]["ГПТекст"]);
            }

            object кодСотрудника = null;
            if (dtSH.Rows.Count == 1) кодСотрудника = dtSH.Rows[0]["КодСотрудника"];
            else кодСотрудника = dtSC.Rows[0]["КодСотрудника"];

            cm.Parameters.Add("@КодСотрудника1", кодСотрудника);
            cm.Parameters.Add("@КодРесурса1", dtSC.Rows[0]["КодВалюты"]);
            cm.Parameters.Add("@Text100_2", dtSC.Rows[0]["ПодписьПродавца"]);
            cm.Parameters.Add("@Text100_3", dtSC.Rows[0]["ПодписьБухгалтераПродавца"]);
            cm.Parameters.Add("@int1", кодВидаТранспорта);

            cm.Parameters.Add("@КодДокумента", SqlDbType.Int, 4);
            cm.Parameters["@КодДокумента"].Direction = ParameterDirection.InputOutput;

            cm.ExecuteNonQuery();
            if (cm.Parameters["@КодДокумента"].Value.Equals(DBNull.Value))
            {
                throw new Exception("Ошибка при создании документа отгрузки.");
            }

            кодДокументаОтгрузки = (int) cm.Parameters["@КодДокумента"].Value;

            if (!dtSC.Rows[0]["КодПриложения"].Equals(DBNull.Value))
                MakeLinkDoc(cnn, tran, (int) dtSC.Rows[0]["КодПриложения"], кодДокументаОтгрузки, 599);
        }


        private void Insert_Товары(int кодДокументаОтгрузки, int кодДокументаСчета, int кодОтгрузки,
            DataTable dtSHSC_Proc, DataTable dtSCPosP, DataTable dtSCPosEmptyP, SqlConnection cnn, SqlTransaction tran,
            string cnString, ref int кодТовара)
        {
            var кодПокупателя = -1;
            var кодПродавца = -1;
            var кодДоговораПК = -1;

            var dv = new DataView();
            dv.Table = dtSHSC_Proc;

            //получить данные по служебке
            GetDataBySZ(кодОтгрузки, ref кодПродавца, ref кодПокупателя, ref кодДоговораПК, cnString);

            var dt = dtSCPosP;
            if (dtSCPosEmptyP.Rows.Count > 0) dt = dtSCPosEmptyP;

            SqlCommand cm = null;

            for (var i = 0; i < dt.Rows.Count; i++)
            {
                cm = new SqlCommand();
                cm.CommandText = @"

INSERT vwОтгрузки ( КодДокумента, КодСчетаФактуры, КодРесурса, Ресурс, КодПроцессинга, Количество,
	ЕдиницаИзмерения, Цена, СтавкаНДС, Акциз, НДС, Сумма, Всего, СтранаПроисхождения, НомерГТД,
	ПорядокВСчетеФактуры, ПорядокВДокументе, Продавец, Покупатель, ДоговорПК)
VALUES	(@КодДокумента,  @КодСчетаФактуры, @КодРесурса, @Ресурс, @КодПроцессинга, @Количество,
	@ЕдиницаИзмерения, @Цена, @СтавкаНДС, @Акциз, @НДС, @Сумма, @Всего, @СтранаПроисхождения, @НомерГТД,
	@ПорядокВСчетеФактуры, @ПорядокВДокументе, @Продавец, @Покупатель, @ДоговорПК)
SET @КодОтгрузки = SCOPE_IDENTITY()
";
                cm.Connection = cnn;
                cm.Transaction = tran;

                cm.Parameters.Add("@КодДокумента",
                    (кодДокументаОтгрузки == -1) ? DBNull.Value : (object) кодДокументаОтгрузки);
                cm.Parameters.Add("@КодСчетаФактуры", кодДокументаСчета);
                cm.Parameters.Add("@КодРесурса", dt.Rows[i]["КодРесурса"]);
                cm.Parameters.Add("@Ресурс", dt.Rows[i]["РесурсТекст"]);

                dv.RowFilter = "КодРесурса=" + dt.Rows[i]["КодРесурса"];

                if (dv.Count == 1)
                    cm.Parameters.Add("@КодПроцессинга", dv[0]["КодПроцессинга"]);
                else
                    cm.Parameters.Add("@КодПроцессинга", DBNull.Value);

                cm.Parameters.Add("@Количество", dt.Rows[i]["Количество"]);
                cm.Parameters.Add("@ЕдиницаИзмерения", dt.Rows[i]["Единица"]);
                cm.Parameters.Add("@Цена", dt.Rows[i]["Цена"]);
                cm.Parameters.Add("@СтавкаНДС", dt.Rows[i]["СтавкаНДС"]);
                cm.Parameters.Add("@Акциз", dt.Rows[i]["Акциз"]);
                cm.Parameters.Add("@НДС", dt.Rows[i]["НДС"]);
                cm.Parameters.Add("@Сумма", dt.Rows[i]["Сумма"]);
                cm.Parameters.Add("@Всего", dt.Rows[i]["Всего"]);
                cm.Parameters.Add("@СтранаПроисхождения", dt.Rows[i]["КодСтраныПроисхождения"]);
                cm.Parameters.Add("@НомерГТД", dt.Rows[i]["НомерГТД"]);
                cm.Parameters.Add("@ПорядокВСчетеФактуры", dt.Rows[i]["ПорядокВСчете"]);
                cm.Parameters.Add("@ПорядокВДокументе", dt.Rows[i]["ПорядокВОтгрузке"]);
                cm.Parameters.Add("@Продавец", (кодПродавца == -1) ? DBNull.Value : (object) кодПродавца);
                cm.Parameters.Add("@Покупатель", (кодПокупателя == -1) ? DBNull.Value : (object) кодПокупателя);
                cm.Parameters.Add("@ДоговорПК", (кодДоговораПК == -1) ? DBNull.Value : (object) кодДоговораПК);

                cm.Parameters.Add("@КодОтгрузки", SqlDbType.Int, 4);
                cm.Parameters["@КодОтгрузки"].Direction = ParameterDirection.Output;

                cm.ExecuteNonQuery();
                кодТовара = (int) cm.Parameters["@КодОтгрузки"].Value;
            }
            if (dt.Rows.Count != 1) кодТовара = -1;
        }


        private void Insert_Транспорт(int кодДокументаОтгрузки, int кодДокументаСчета, int кодТовара,
            DataTable dtSHSC_Proc, DataTable dtSCPosT, DataTable dtSCPosEmptyT, SqlConnection cnn, SqlTransaction tran)
        {
            var dv = new DataView();
            dv.Table = dtSHSC_Proc;

            SqlCommand cm = null;
            var dt = dtSCPosT;
            if (dtSCPosEmptyT.Rows.Count > 0) dt = dtSCPosEmptyT;

            for (var i = 0; i < dt.Rows.Count; i++)
            {
                cm = new SqlCommand();
                cm.CommandText = @"
INSERT vwУслуги (	КодДокумента, КодСчетаФактуры, КодОтгрузки, КодРесурса, Ресурс, КодПроцессинга, ЕдиницаИзмерения, Количество, Цена, СтавкаНДС,
	НДС, Сумма, Всего, ПорядокВСчетеФактуры)
SELECT	@КодДокумента, @КодСчетаФактуры, @КодОтгрузки, @КодРесурса, @Ресурс, @КодПроцессинга, @ЕдиницаИзмерения, @Количество, @Цена, @СтавкаНДС,
	@НДС, @Сумма, @Всего, @ПорядокВСчетеФактуры
";
                cm.Connection = cnn;
                cm.Transaction = tran;

                cm.Parameters.Add("@КодДокумента",
                    (кодДокументаОтгрузки == -1) ? DBNull.Value : (object) кодДокументаОтгрузки);
                cm.Parameters.Add("@КодСчетаФактуры", кодДокументаСчета);
                cm.Parameters.Add("@КодОтгрузки", (кодТовара == -1) ? DBNull.Value : (object) кодТовара);
                cm.Parameters.Add("@КодРесурса", dt.Rows[i]["КодРесурса"]);
                cm.Parameters.Add("@Ресурс", dt.Rows[i]["РесурсТекст"]);

                dv.RowFilter = "КодРесурса=" + dt.Rows[i]["КодРесурса"];

                if (dv.Count == 1)
                    cm.Parameters.Add("@КодПроцессинга", dv[0]["КодПроцессинга"]);
                else
                    cm.Parameters.Add("@КодПроцессинга", DBNull.Value);

                cm.Parameters.Add("@Количество", dt.Rows[i]["Количество"]);
                cm.Parameters.Add("@ЕдиницаИзмерения", dt.Rows[i]["Единица"]);
                cm.Parameters.Add("@Цена", dt.Rows[i]["Цена"]);
                cm.Parameters.Add("@СтавкаНДС", dt.Rows[i]["СтавкаНДС"]);
                cm.Parameters.Add("@НДС", dt.Rows[i]["НДС"]);
                cm.Parameters.Add("@Сумма", dt.Rows[i]["Сумма"]);
                cm.Parameters.Add("@Всего", dt.Rows[i]["Всего"]);
                cm.Parameters.Add("@ПорядокВСчетеФактуры", dt.Rows[i]["ПорядокВСчете"]);

                cm.ExecuteNonQuery();
            }
        }

        #endregion
    }
}