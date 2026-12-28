using System;
using System.Configuration;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.Config;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Buh
{
	public enum Справочники1С : int
	{
		Валюты = 4,
		Номенклатура = 7,
		СтатьиЗатрат = 16,
		КлассификаторЕдиницИзмерения = 18,
		КлассификаторСтранМира = 19,
		КодыПодакцизныхТоваров = 12,
		СтавкиАкциза = 13,
		ФизическиеЛица = 17,
		Банки = 2,
		Контрагенты = 6,
		Склады = 14,
		СкладыКомпании = 66,
		БанковскиеСчета = 3,
		Процессинги = 11,
		Пользователи = 10,
		ДоговорыВзаиморасчетов = 65,
		ДоговорыКонтрагентов = 5,
		ПодразделенияКомпании = 67,
		Сотрудники = 68,
	}


	public enum СправочникиSca : int
	{
		Склады = 7,
		Поставщики = 8,
		Покупатели = 9,
		Ресурсы = 10,
		Валюты = 15,
		СтавкиНДС = 16,
		Банки = 17,
		СтатьиЗатрат = 18,
		СтраныМира = 19,
	}


	public enum СправочникиОУ : int
	{
		Ресурсы = 6,
		ЕдиницыИзмерения = 7,
		ВидыПодакцизныхТоваров = 8,
		Лица = 1,
		Склады = 2,
		Процессинги = 9,
		Сотрудники = 4,
		Договора = 14,
		СтраныМира = 15,
		СтатьиЗатрат = 3

	}


	public class BuhModule : DBModule
	{
		
		public string GetNameDirectoryOU(int id)
		{
			DataTable dt = new DataTable();
			Find("Select * FROM СправочникиОУ WHERE КодСправочникаОУ=" + id, dt);

			if (dt.Rows.Count != 1) return "";

			return dt.Rows[0]["СправочникОУ"].ToString();
		}

		public void FillЭкспортировано(DataTable dt, СправочникиОУ справочникОУ, int кодОУ, Справочники1С справочник1C)
		{
			FillЭкспортировано(dt, справочникОУ, кодОУ, справочник1C, 0);
		}


		public void FillЭкспортировано(DataTable dt, СправочникиОУ справочникОУ, int кодОУ, Справочники1С справочник1C, int food)
		{
			dt.Rows.Clear();
			SqlDataAdapter da = new SqlDataAdapter("sp_1s_СписокЭкспортировано", ConnectionString);
			da.SelectCommand.CommandType = CommandType.StoredProcedure;
			da.SelectCommand.Parameters.Add("@КодСправочникаОУ", (int)справочникОУ);
			da.SelectCommand.Parameters.Add("@Код", кодОУ);
			da.SelectCommand.Parameters.Add("@КодСправочника1с", (int)справочник1C);
			
			if (food > 0) da.SelectCommand.Parameters.Add("@Food", food);

			/*			System.Data.Common.DataTableMapping mp = da.TableMappings.Add( "", "Экспортировано" );
						mp.ColumnMappings.Add( "КодСправочника1С", "КодСправочника1С" );
						mp.ColumnMappings.Add( "Справочник1С", "Справочник1С" );
						mp.ColumnMappings.Add( "КодЛица", "КодБухгалтерии" );
						mp.ColumnMappings.Add( "Бухгалтерия", "Бухгалтерия" );
						mp.ColumnMappings.Add( "Cnt", "Количество" );
			*/
			try
			{
				da.Fill(dt);
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, da.SelectCommand);
			}
		}


		


		public void FillХозОперацииByID(DataTable dt, int КодХозОперации)
		{
			SqlCommand cmd = new SqlCommand("SELECT * FROM ХозОперации WHERE КодХозОперации=@КодХозОперации");
			cmd.Parameters.Add("@КодХозОперации", КодХозОперации);
			Env.Buh.Find(cmd, dt);
		}


		public void FillХозОперации_ПроводкиByКодХозОперации(DataTable dt, int КодХозОперации)
		{
			SqlCommand cmd = new SqlCommand("SELECT * FROM ХозОперации_Проводки WHERE КодХозОперации=@КодХозОперации");
			cmd.Parameters.Add("@КодХозОперации", КодХозОперации);
			Env.Buh.Find(cmd, dt);
		}


		public void FillПоляХозОперацийByКодХозОперации(DataTable dt, int КодХозОперации)
		{
			SqlCommand cmd = new SqlCommand("SELECT * FROM ПоляХозОпераций WHERE КодХозОперации=@КодХозОперации");
			cmd.Parameters.Add("@КодХозОперации", КодХозОперации);
			Env.Buh.Find(cmd, dt);
		}


		public BuhModule()
		    : base(Settings.DS_Buh)
		{
		}


		public BuhModule(string connectionString) : base(connectionString)
		{
		}


		private DataTable GetXmlSchema_HO(int idHO)
		{
			DataTable dtHO = new DataTable("HO");

			//получаем данные по документу и хоз операции
			SqlCommand cmd = new SqlCommand(@"
SELECT dbo.ХозОперации.КодДокумента1С, dbo.ХозОперации.ХозОперация, dbo.ХозОперации.Описание
FROM dbo.Документы1С
	INNER JOIN dbo.ХозОперации ON dbo.Документы1С.КодДокумента1С = dbo.ХозОперации.КодДокумента1С
WHERE dbo.ХозОперации.КодХозОперации = @КодХозОперации");
			cmd.Parameters.Add("@КодХозОперации", idHO);
			Env.Buh.Find(cmd, dtHO);

			return dtHO;
		}


		private DataTable GetXmlSchema_Fields(int idHO)
		{
			DataTable dtFields = new DataTable("Fields");

			//получаем данные по полям хо
			SqlCommand cmd = new SqlCommand(@"
SELECT dbo.ПоляХозОпераций1С.ТабличнаяЧасть1С, dbo.ПоляХозОпераций1С.Поле1С, dbo.Типы1с.Тип, dbo.Типы1с.Вид, dbo.Типы1с.Ключ,
	dbo.Типы1с.ТипКлюча, dbo.ПоляХозОпераций1С.Константа, dbo.Типы1с.КодСправочникаОУ
FROM dbo.ПоляХозОпераций1С
	INNER JOIN dbo.Типы1с ON dbo.ПоляХозОпераций1С.КодТипа1с = dbo.Типы1с.КодТипа1с
WHERE dbo.ПоляХозОпераций1С.КодХозОперации = @КодХозОперации");
			cmd.Parameters.Add("@КодХозОперации", idHO);
			Env.Buh.Find(cmd, dtFields);

			return dtFields;
		}


		private DataTable GetXmlSchema_Source(int idHO)
		{
			DataTable dtSource = new DataTable("Source");

			//получаем данные по источникам данных для табличных частей
			SqlCommand cmd = new SqlCommand(@"
SELECT ТабличнаяЧасть, SQLЗапрос, ConnectionString
FROM dbo.ИсточникиДанныхХО
WHERE КодХозОперации = @КодХозОперации");
			cmd.Parameters.Add("@КодХозОперации", idHO);
			Env.Buh.Find(cmd, dtSource);

			return dtSource;
		}


		public string GetXmlSchemaFromDB(int idHO)
		{
			StringBuilder sb = new StringBuilder();

			DataTable dtHO = GetXmlSchema_HO(idHO);
			DataTable dtFields = GetXmlSchema_Fields(idHO);
			DataTable dtSource = GetXmlSchema_Source(idHO);

			DataView dv = new DataView();

			//заголовок схемы
			sb.Append(@"<ExportScheme params=""ID""");
			sb.Append(@" name=""" + dtHO.Rows[0]["ХозОперация"] + @"""");
			sb.Append(">");

			//заполняем DataSource для документа
			dv.Table = dtSource;
			dv.RowFilter = "ТабличнаяЧасть='Реквизиты'";

			if (dv.Count == 0) throw new Exception("У документа не описана табличная часть Реквизиты.");

			sb.Append(@"<DataSource name=""Doc"" query=""" + dv[0]["SQLЗапрос"] + @""" connectionString=""" + dv[0]["ConnectionString"] + @""">");
			sb.Append(@"<Документ имя=""" + dtHO.Rows[0]["КодДокумента1С"] + @""" base="""" ключ=""Рар_КодДокументаОУ"" значение=""<%Doc.Рар_КодДокументаОУ%>"">");

			//добавляем поля документа
			dv.Table = dtFields;
			dv.RowFilter = "ТабличнаяЧасть1С='Реквизиты'";

			if (dv.Count == 0) throw new Exception("Для табличной части Реквизиты отсутствует список полей.");

			sb.Append(GetXmlSchemaDetailsItems(dv, "Doc"));

			//добавляем табличные части

			dv.Table = dtSource;
			dv.RowFilter = "ТабличнаяЧасть<>'Реквизиты'";

			DataView dvDetails = new DataView();
			for (int i = 0; i < dv.Count; i++)
			{
				dvDetails.Table = dtFields;
				dvDetails.RowFilter = string.Format("ТабличнаяЧасть1С='{0}'", dv[i]["ТабличнаяЧасть"].ToString());

				sb.Append(string.Format(@"<ТабличнаяЧасть имя=""{0}"">", dv[i]["ТабличнаяЧасть"].ToString()));
				sb.Append(string.Format(@"<DataSource name=""{0}"" query=""{1}"" connectionString=""{2}"">", ("tbl" + i), dv[i]["SQLЗапрос"].ToString(), dv[i]["ConnectionString"].ToString()));
				sb.Append("<Row>");
				sb.Append(GetXmlSchemaDetailsItems(dvDetails, ("tbl" + i)));
				sb.Append("</Row>");
				sb.Append("</DataSource>");
				sb.Append("</ТабличнаяЧасть>");

			}

			sb.Append("</Документ>");
			sb.Append("</DataSource>");
			sb.Append("</ExportScheme>");

			return sb.ToString();
		}


		private string GetXmlSchemaDetailsItems(DataView dv, string parentEl)
		{
			StringBuilder sb = new StringBuilder();

			string имя = "";
			string тип = "";
			string вид = "";
			string значение = "";
			string ключ = "";
			string типКлюча = "";
			string uri = "";
			string допАтрибуты = "";

			for (int i = 0; i < dv.Count; i++)
			{
				//<Реквизит имя="ВалютаДокумента" тип="Справочник" вид="Валюты" значение="<%Doc.ВалютаДокумента%>" ключ="Рар_КодСправочникаОУ" uri="?" comment="значение надо брать из выборки"/>

				имя = string.Format(@"имя=""{0}""", dv[i]["Поле1С"].ToString());
				тип = string.Format(@"тип=""{0}""", dv[i]["Тип"].ToString());

				if (dv[i]["Константа"].Equals(""))
					значение = string.Format(@"значение=""<%{0}.{1}%>""", parentEl, dv[i]["Поле1С"].ToString());
				else
					значение = string.Format(@"значение=""{0}""", dv[i]["Константа"].ToString());

				if (dv[i]["Тип"].Equals("Справочник") && (!dv[i]["Вид"].Equals("Организации")))
				{
					if (!dv[i]["КодСправочникаОУ"].Equals(DBNull.Value)) uri = @"uri=""?""";
				}
				if (!dv[i]["Вид"].Equals("")) вид = string.Format(@"вид=""{0}""", dv[i]["Вид"].ToString());
				if (!dv[i]["Ключ"].Equals("")) ключ = string.Format(@"ключ=""{0}""", dv[i]["Ключ"].ToString());
				if (!dv[i]["ТипКлюча"].Equals("")) типКлюча = string.Format(@"типКлюча=""{0}""", dv[i]["ТипКлюча"].ToString());

				//Временное исключение!!!!!!!!!!!!!!!!
				if (dv[i]["Поле1С"].Equals("ДоговорКонтрагента"))
					допАтрибуты = string.Format(@"поВладельцу=""<%{0}.{1}%>""", parentEl, "Контрагент");

				//************************************

				sb.Append(string.Format("<Реквизит {0} {1} {2} {3} {4} {5} {6} {7} />", имя, тип, вид, значение, ключ, типКлюча, uri, допАтрибуты));

				имя = "";
				тип = "";
				вид = "";
				значение = "";
				ключ = "";
				типКлюча = "";
				uri = "";
				допАтрибуты = "";
			}

			return sb.ToString();
		}
	}
}