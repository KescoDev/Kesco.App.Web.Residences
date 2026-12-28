using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Config;


namespace Kesco.Lib.Web.DataObjectModel.Business.Documents
{
	public class Field
	{
		int		id;					//КодПоляДокумента
		int		typeID;				//КодТипаПоля
		string	name;				//ПолеДокумента
		string	column;				//КолонкаТаблицы
		bool	allowNulls;			//Обязательность
		int		scale;				//ЧислоДесятичныхЗнаков
		string	searchUrl;			//URLПоиска
		string	searchParams;		//ПараметрыПоиска
		string	searchCaption;		//ЗаголовокФормыПоиска


		string  connectionString;	//строка подключения
		string	dataSourceString;	//SQLЗапрос
		string	serviceUrl;			//Сервис
		string	detailsUrl;			//Сущность

		bool	multipleChoice;		//Множественный выбор
		bool	documentBasis;		//Документ-основание


		#region ACCESSORS


		public int ID
		{
			get
			{
				return id;
			}
		}
		public int TypeID
		{
			get
			{
				return typeID;
			}
		}
		/// <summary>
		/// имя поля в запросе (описание поля)
		/// </summary>
		public string Name
		{
			get
			{
				return name;
			}
		}


		/// <summary>
		/// имя колонки таблицы, в которой хранится поле
		/// </summary>
		public string Column
		{
			get
			{
				return column;
			}
		}

		public bool AllowNulls
		{
			get
			{
				return allowNulls;
			}
		}


		public string SearchUrl
		{
			get
			{
				return searchUrl;
			}
		}
		/// <summary>
		/// заголовок формы поиска
		/// </summary>
		public string SearchCaption
		{
			get
			{
				return searchCaption;
			}
		}
		public string SearchParams
		{
			get
			{
				return searchParams;
			}
		}

		public string SearchUrlParams
		{
			get
			{
				return SearchUrl+(SearchParams.Length>0?(SearchUrl.IndexOf("?")>0?"&":"?")+SearchParams:"");;
			}
		}

		/// <summary>
		/// число десятичных знаков для полей типа decimal
		/// </summary>
		public int Scale
		{
			get
			{
				return scale;
			}
		}

		public string ServiceUrl
		{
			get
			{
				return serviceUrl;
			}
		}
		public string DetailsUrl
		{
			get
			{
				return detailsUrl;
			}
		}

		/// <summary>
		/// поле SQLЗапрос в БД
		/// </summary>
		public string DataSourceString
		{
			get
			{
				return dataSourceString;
			}
		}
		/// <summary>
		/// поле строка подключения в БД
		/// </summary>
		public string ConnectionString
		{
			get
			{
				return connectionString;
			}
		}

		public bool MultipleChoice
		{
			get
			{
				return multipleChoice;
			}
		}

		public bool DocumentBasis
		{
			get
			{
				return documentBasis;
			}
		}


		public string List
		{
			get
			{
				if (ConnectionString.Length==0) return DataSourceString;

				string list="";

				DataTable dt = new DataTable();
				SqlDataAdapter da = new SqlDataAdapter(DataSourceString,ConnectionString);
				try
				{
					da.Fill(dt);
					for(int i=0;i<dt.Rows.Count;i++)
						list+=(list.Length>0?";":"")+dt.Rows[i][0].ToString()+";"+dt.Rows[i][1].ToString();
				}
				catch( Exception ex )
				{
					throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
				}

				return list;
			}
		}

		#endregion


		public static Field[] GetFields(DocumentType docType)
		{
			string query=@"SELECT * FROM Документы.dbo.ПоляДокументов T0
INNER JOIN Документы.dbo.ТипыПолей T1 ON T0.КодТипаПоля = T1.КодТипаПоля
WHERE T0.КодТипаДокумента="+docType.ID+@"
ORDER BY ПорядокПоляДокумента";

			DataTable dt = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(query,Settings.DS_document);

			try
			{
				da.Fill(dt);
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
			}

			DataRow row;
			Field[] ret = new Field[dt.Rows.Count];
			for(int i=0;i<ret.Length;i++)
			{
				ret[i]=new Field();
				row=dt.Rows[i];

				ret[i].id=(int)row["КодПоляДокумента"];
				ret[i].typeID=(int)row["КодТипаПоля"];
				ret[i].name = row.IsNull("ПолеДокумента")?"":(string)row["ПолеДокумента"];
				ret[i].column = row.IsNull("КолонкаТаблицы")?"":(string)row["КолонкаТаблицы"];
				ret[i].allowNulls = row.IsNull("Обязательность")?true:!(bool)row["Обязательность"];
				ret[i].multipleChoice = row.IsNull("ИмяПоля")?false:row["ИмяПоля"].ToString().Equals("#");
				ret[i].documentBasis = row.IsNull("ИмяПоля")?false:row["ИмяПоля"].ToString().Equals("$");
				ret[i].scale = row.IsNull("ЧислоДесятичныхЗнаков")?0:(int)row["ЧислоДесятичныхЗнаков"];

				ret[i].searchUrl = row.IsNull("URLПоиска")?"":Regex.Replace((string)row["URLПоиска"],"@([a-z_]{1,})",new MatchEvaluator(Settings.UrlEvaluator),RegexOptions.IgnoreCase);
				ret[i].searchParams = row.IsNull("ПараметрыПоиска")?"":Regex.Replace((string)row["ПараметрыПоиска"],"@([a-z_]{1,})",new MatchEvaluator(Settings.UrlEvaluator),RegexOptions.IgnoreCase);
				ret[i].searchCaption = row.IsNull("ЗаголовокФормыПоиска")?"":Regex.Replace((string)row["ЗаголовокФормыПоиска"],"@([a-z_]{1,})",new MatchEvaluator(Settings.UrlEvaluator),RegexOptions.IgnoreCase);

				ret[i].connectionString = row.IsNull("СтрокаПодключения")?"":Regex.Replace((string)row["СтрокаПодключения"],"@([a-z_]{1,})",new MatchEvaluator(Settings.UrlEvaluator),RegexOptions.IgnoreCase);
				ret[i].dataSourceString = row.IsNull("SQLЗапрос")?"":(string)row["SQLЗапрос"];

				ret[i].serviceUrl= row.IsNull("Сервис")?"":Regex.Replace((string)row["Сервис"],"@([a-z_]{1,})",new MatchEvaluator(Settings.UrlEvaluator),RegexOptions.IgnoreCase);
				ret[i].detailsUrl= row.IsNull("Сущность")?"":Regex.Replace((string)row["Сущность"],"@([a-z_]{1,})",new MatchEvaluator(Settings.UrlEvaluator),RegexOptions.IgnoreCase);

			}
			return ret;
		}


	}
}
