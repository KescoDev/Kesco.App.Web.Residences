using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;

using Kesco.Lib.Log;
using Kesco.Lib.Web.Corporate;
using Kesco.Lib.Web.Entities;

using Convert = Kesco.Lib.Web.ConvertExtention.Convert;

namespace Kesco.Lib.Web.DocTypes
{
	public class Field : Entity, IFormattable
	{
		/// <summary>
		/// Маппинг имен полей в таблице ПоляДокументов на имена свойств объекта
		/// </summary>
		private static readonly StringDictionary defaultMapping;

		static Field()
		{
			defaultMapping = new StringDictionary();
			defaultMapping.Add("КодПоляДокумента", "id");
			defaultMapping.Add("КодТипаДокумента", "docType");
			defaultMapping.Add("ПорядокПоляДокумента", "order");
			defaultMapping.Add("ПолеДокумента", "name");
			defaultMapping.Add("ПолеДокументаEn", "nameEn");
			defaultMapping.Add("ПолеДокументаEt", "nameEt");
			defaultMapping.Add("КолонкаТаблицы", "columnName");
			defaultMapping.Add("Обязательность", "isRequired");
			defaultMapping.Add("КодТипаПоля", "fieldType");
			defaultMapping.Add("ЧислоДесятичныхЗнаков", "decimalScale");
			defaultMapping.Add("URLПоиска", "searchUrl");
			defaultMapping.Add("МножественныйВыбор", "multipleChoice");
			defaultMapping.Add("ПараметрыПоиска", "searchParams");
			defaultMapping.Add("ЗаголовокФормыПоиска", "caption");
			defaultMapping.Add("СтрокаПодключения", "connectionString");
			defaultMapping.Add("Описание", "dscr");
			defaultMapping.Add("SQLЗапрос", "sqlQuery");
			defaultMapping.Add("Изменил", "editor");
			defaultMapping.Add("Изменено", "edited");
		}


		public Field(string id) : base(id, "DocFld", Env.DBM_DocType)
		{
			ContextLiver = true;
		}

		/// <summary>
		/// Маппинг имен полей в таблице ПоляДокументов на имена свойств объекта
		/// </summary>
		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		/// <summary>
		/// Подпись к полю документа
		/// </summary>
		public string _Name
		{
			get { return GetProp("name"); }
		}

		/// <summary>
		/// Подпись к полю документа на английском
		/// </summary>
		public string _NameEn
		{
			get { return GetProp("nameEn"); }
		}


		/// <summary>
		/// Подпись к полю документа на английском
		/// </summary>
		public string _NameEt
		{
			get { return GetProp("nameEt"); }
		}


		/// <summary>
		/// Имя поля таблицы ДокументыДанные
		/// </summary>
		public string _ColumnName
		{
			get { return GetProp("columnName"); }
		}

		/// <summary>
		/// Код типа поля
		/// </summary>
		public string _FieldType
		{
			get { return GetProp("fieldType"); }
		}

		public string _DecimalScale
		{
			get { return GetProp("decimalScale"); }
		}

		public string _SearchUrl
		{
			get { return GetProp("searchUrl"); }
		}

		/// <summary>
		/// Множественный выбор
		/// </summary>
		public string _MultipleChoice
		{
			get { return GetProp("multipleChoice"); }
		}

		/// <summary>
		/// Параметры, передаваемые в селектор поля
		/// </summary>
		public string _SearchParams
		{
			get { return GetProp("searchParams"); }
		}

		/// <summary>
		/// Заголовок Формы поиска
		/// </summary>
		public string _Caption
		{
			get { return GetProp("caption"); }
		}

		/// <summary>
		/// Обязательность
		/// </summary>
		public string _IsRequired
		{
			get { return GetProp("isRequired"); }
		}

		/// <summary>
		/// Connection для выполнения подзапроса
		/// </summary>
		public string _ConnectionString
		{
			get { return GetProp("connectionString"); }
		}

		/// <summary>
		/// Подзапрос для заполнения Select контрола
		/// </summary>
		public string _SqlQuery
		{
			get { return GetProp("sqlQuery"); }
			set { SetProp("sqlQuery", value); }
		}

		/// <summary>
		/// Описание поля
		/// </summary>
		public string _Description
		{
			get { return GetProp("dscr"); }
		}

		/// <summary>
		/// Подпись к полю документа на языке, заданном пользователю
		/// </summary>
		public string Name
		{
			get
			{
				var p = new ContextParams();
				if (p._CurrentEmployee.Length > 0)
				{
					switch (p.CurrentEmployee._Language)
					{
						case "ru":
							return HttpUtility.HtmlEncode(_Name);
						case "en":
							return HttpUtility.HtmlEncode(_NameEn);
						case "et":
							return HttpUtility.HtmlEncode(_NameEt);
					}
				}

				return HttpUtility.HtmlEncode(_NameEn);
			}
		}

		/// <summary>
		/// см. _ColumnName
		/// </summary>
		public string ColumnName
		{
			get { return _ColumnName; }
		}

		/// <summary>
		/// см. _Caption
		/// </summary>
		public string Caption
		{
			get { return _Caption; }
		}

		/// <summary>
		/// см. _SearchParams
		/// </summary>
		public string Search_Params
		{
			get { return _SearchParams; }
		}

		/// <summary>
		/// Обязательность
		/// </summary>
		public bool IsRequired
		{
			get { return Convert.Str2Bool(_IsRequired, false); }
		}

		/// <summary>
		/// Множественный выбор
		/// </summary>
		public bool MultipleChoice
		{
			get { return Convert.Str2Bool(_MultipleChoice, false); }
		}

		public string TextLength
		{
			get
			{
				Match m = Regex.Match(_ColumnName, @"Text(\d*)_", RegexOptions.IgnoreCase);
				if (m.Success) return m.Groups[1].Value;
				return "300";
			}
		}

		public int DecimalScale
		{
			get { return int.Parse(_DecimalScale); }
		}

		public FieldType FieldType
		{
			get { return _FieldType.Length == 0 ? null : new FieldType(_FieldType); }
		}

		public string Search_SearchFormUrl
		{
			get { return TranslateURL(_SearchUrl) + "&title=" + Caption; }
		}

		public string Search_ServiceUrl
		{
			get { return TranslateURL(FieldType.WebServiceUrl); }
		}

		public string Search_InfoFormUrl
		{
			get { return TranslateURL(FieldType.WebFormUrl); }
		}


		public string ListItems
		{
			get
			{
				string cn = _ConnectionString;
				string query = _SqlQuery;

				if (cn.Length == 0) return query;
				cn = TranslateURL(cn);
				string list = "";

				var dt = new DataTable();
				var da = new SqlDataAdapter(query, cn);
				try
				{
					da.Fill(dt);
					for (int i = 0; i < dt.Rows.Count; i++)
						list += (list.Length > 0 ? ";" : "") + dt.Rows[i][0] + ";" + dt.Rows[i][1];
				}
				catch (Exception ex)
				{
					throw new DetailedException(ex.Message, ex, da.SelectCommand);
				}

				return list;
			}
		}

		#region IFormattable Members

		public string ToString(string format, IFormatProvider formatProvider)
		{
			string lang = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;

			switch (lang)
			{
				case "ru":
					return _Name;
				case "et":
					return _NameEt;
				default:
					return _NameEn;
			}
		}

		#endregion

		public void FillItems(NameValueCollection items)
		{
			string cn = _ConnectionString;
			string query = _SqlQuery;

			if (cn.Length == 0)
			{
				string[] arr = query.Split(';');
				int i = 0;
				while (i + 1 < arr.Length)
					items.Add(arr[i++], arr[i++]);
				return;
			}

			cn = TranslateURL(cn);

			var dt = new DataTable();
			var da = new SqlDataAdapter(query, cn);
			try
			{
				da.Fill(dt);
				for (int i = 0; i < dt.Rows.Count; i++)
					items.Add(dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString());
			}
			catch (Exception ex)
			{
				throw new DetailedException(ex.Message, ex, da.SelectCommand);
			}
		}


		public override void Load()
		{
			var dt = new DataTable();
			Env.DBM_DocType.Find(string.Format(SQLQueries.q_ПоляДокументов_ПолеДокумента, _ID), dt);
			if (dt.Rows.Count == 1)
				Populate(dt.Rows[0], DefaultMapping);
			else props[strPropUnavailable] = strValTrue;
		}


		public static string TranslateURL(string url)
		{
			return Regex.Replace(url, "@([_A-ZА-Я0-9]+)", ReplaceCC, RegexOptions.IgnoreCase);
		}


		private static string ReplaceCC(Match m)
		{
			return ConfigurationManager.AppSettings[m.Groups[1].Value];
		}


		public string ToString(string lang)
		{
			switch (lang)
			{
				case "ru":
					return _Name;
				case "et":
					return _NameEt;
				default:
					return _NameEn;
			}
		}

		public new string ToString()
		{
			return ToString(Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName);
		}
	}
}