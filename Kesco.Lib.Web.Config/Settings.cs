using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Kesco.Lib.Web.Config
{
	public delegate Settings GetSettingsDelegate();

	public class Settings
	{
		public const string NDS_ID_DEFAULT = "10";
		public const string NDS_SPEC_ID_DEFAULT = "4";

		public const string langRu = "ru";
		public const string langEn = "en";
		public static string uri_Support;
		public static string smtpServer;
		public static string email_Support;
		public static string appName;

		/// <summary>
		///     Дата перехода на новые названия инкотермс в таможенном классификаторе
		/// </summary>
		public static DateTime incoterms_date = DateTime.MaxValue;

		public static string version_1s_buh;
		public static string doc_form;
		public static string doc_search;
		public static string doc_srv;
		public static string rpt_tradeSverka;
		public static string rpt_rwreestr;
		public static string rpt_deliverySvodka;
		public static string rpt_tradeSverkaAgent;
		public static string rpt_tradeOborotka;
		public static string rpt_tradeOborotkaDetail;
		public static string report_srv;
		public static string report;
		public static string DS_proc;
		public static string DS_person;
		public static string DS_document;
		public static string DS_cashflowitem;
		public static string DS_user;
		public static string DS_errors;
		public static string DS_resource;
		public static string DS_Biznes;
		public static string DS_Buh;
		public static string DS_find;
		public static string person_search;
		public static string person_form;
		public static string person_srv;
		public static string person_jp_add;
		public static string person_np_add;
		public static string store_search;
		public static string store_form;
		public static string store_srv;
		public static string user_photo;
		public static string user_search;


		public static string user_srv;
		public static string resource_search;
		public static string resource_form;
		public static string resource_srv;
		public static string business_project_search;
		public static string business_project_form;
		public static string bproject_srv;
		public static string cash_flow_item_search;
		public static string cash_flow_item_form;
		public static string cash_flow_item_srv;
		public static string tran_supp_search;
		public static string tran_srv;
		public static string tran_supp;
		public static string tran_payment;
		public static string rwstation_search;
		public static string rwstation_srv;
		public static string area_search;
		public static string area_srv;
		public static string equipment_form;
		public static string equipment_soft;
		public static string equipment_advUsl;
		public static string equipment_accounting;
		public static string equipment_computer;
		public static string equipment_license;


		public static string equipment_finder;
		public static string tel_finder;

		public static string equipment_search;
		public static string postphone_search;
		public static string net_form;

		public static string domain;
		public static string shipment_search;
		public static string shipment_form;
		public static string delivery_search;
		public static string delivery_form;
		public static string socket_search;
		public static string tel_search;
		public static string tel_form;
		public static string location_search;
		public static string location_srv;
		public static string model_search;
		public static string model_form;
		public static string sim_form;
		public static string roles_search;
		public static string role_form;
		public static string dirs_search;
		public static string styles;
		public static string styles_js;
		public static string styles_cache;
		public static string styles_path;
		public static string budgetline_form;
		public static string budgetline_search;
		public static string setting_srv;
		public static string settings_form_location;
		public static string settings_form_location_adv;
		public static string dialer_form;
		public static string export1s;
		public static string export1s_dir;
		public static string proxy1s;

		public static string powerUser;
		public static string somiteknoId;
		public static string balticId;
		public static string expenseitem_srv;
		public static string expenseitem_form;
		public static string expenseitem_search;
		public static string processing_search;
		public static string processing_form;
		public static string processing_srv;
		public static string person_resource_form;
		public static string residences_search;
		public static string types_search;
		public static string nalogType;
		public static string DS_theme;
		public static string theme_search;
		public static string theme_form;
		public static string catalog_form;
		public static string doc_makelink;
		public static string error_form;
		public static string error_search;
		public static string tree_strategy_search;
		public static string employee_form;
		//статический конструктор, в котором инициализируются все переменные
		static Settings()
		{
			domain = ConfigurationManager.AppSettings["Domain"];
			version_1s_buh = ConfigurationManager.AppSettings["Version_1S_Buh"];

			DS_person = ConfigurationManager.AppSettings["DS_person"];
			DS_proc = ConfigurationManager.AppSettings["DS_person"];
			DS_document = ConfigurationManager.AppSettings["DS_doc"];
			DS_cashflowitem = ConfigurationManager.AppSettings["DS_cashflowitem"];
			DS_user = ConfigurationManager.AppSettings["DS_user"];
			DS_errors = ConfigurationManager.AppSettings["DS_errors"];
			DS_resource = ConfigurationManager.AppSettings["DS_resource"];
			DS_Biznes = ConfigurationManager.AppSettings["DS_Biznes"];
			DS_Buh = ConfigurationManager.AppSettings["DS_Buh"];
			DS_find = ConfigurationManager.AppSettings["DS_find"];
			DS_theme = ConfigurationManager.AppSettings["DS_theme"];


			email_Support = ConfigurationManager.AppSettings["Email_Support"];
			uri_Support = ConfigurationManager.AppSettings["URI_Support"];
			smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
			appName = ConfigurationManager.AppSettings["AppName"];

			// Сделано на время - пока параметр не будет добавлен в глобальный web.config
			if (ConfigKeyExists("incoterms_date"))
				incoterms_date = DateTime.ParseExact(ConfigurationManager.AppSettings["incoterms_date"], "yyyy.MM.dd",
				    CultureInfo.InvariantCulture);

			doc_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_doc_search"]);
			doc_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_doc_form"]);
			doc_srv = ConfigurationManager.AppSettings["doc_srv"];

			person_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_person_search"]);
			person_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_person_form"]);
			person_srv = ConfigurationManager.AppSettings["URI_person_srv"];
			person_jp_add = GetCorrectURI(ConfigurationManager.AppSettings["URI_person_jp_add"]);
			person_np_add = GetCorrectURI(ConfigurationManager.AppSettings["URI_person_np_add"]);


			store_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_store_search"]);
			store_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_store_form"]);
			store_srv = ConfigurationManager.AppSettings["URI_store_srv"];

			cash_flow_item_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_cashflowitem_search"]);
			cash_flow_item_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_cashflowitem_form"]);
			cash_flow_item_srv = ConfigurationManager.AppSettings["URI_cashflowitem_srv"];

			user_photo = GetCorrectURI(ConfigurationManager.AppSettings["URI_user_photo"]);
			user_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_user_search"]);
			user_srv = ConfigurationManager.AppSettings["URI_user_srv"];

			resource_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_resource_search"]);
			resource_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_resource_form"]);
			resource_srv = ConfigurationManager.AppSettings["URI_resource_srv"];

			location_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_location_search"]);
			location_srv = ConfigurationManager.AppSettings["URI_location_srv"];
			socket_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_socket_search"]);
			tel_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_tel_search"]);
			tel_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_tel_form"]);
			model_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_model_search"]);
			model_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_model_form"]);
			sim_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_sim_form"]);

			roles_search = ConfigurationManager.AppSettings["URI_roles_search"];
			role_form = ConfigurationManager.AppSettings["URI_role_form"];
			dirs_search = ConfigurationManager.AppSettings["URI_dirs_search"];

			business_project_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_bproject_form"]);
			business_project_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_bproject_search"]);
			bproject_srv = ConfigurationManager.AppSettings["URI_bproject_srv"];

			tran_supp_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_tran_supp_search"]);
			tran_srv = ConfigurationManager.AppSettings["URI_tran_srv"];
			tran_supp = GetCorrectURI(ConfigurationManager.AppSettings["URI_tran_supp"]);
			tran_payment = GetCorrectURI(ConfigurationManager.AppSettings["URI_tran_payment"]);

			rwstation_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_rwstation_search"]);
			rwstation_srv = ConfigurationManager.AppSettings["URI_rwstation_srv"];

			area_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_area_search"]);
			area_srv = ConfigurationManager.AppSettings["URI_area_srv"];

			equipment_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_Equipment_form"]);
			equipment_soft = GetCorrectURI(ConfigurationManager.AppSettings["URI_Equipment_soft"]);
			equipment_advUsl = GetCorrectURI(ConfigurationManager.AppSettings["URI_Equipment_advUsl"]);
			equipment_accounting = GetCorrectURI(ConfigurationManager.AppSettings["URI_Equipment_accounting"]);
			equipment_computer= GetCorrectURI(ConfigurationManager.AppSettings["URI_Equipment_computer"]);
			equipment_license = GetCorrectURI(ConfigurationManager.AppSettings["URI_Equipment_license"]);

			equipment_finder = GetCorrectURI(ConfigurationManager.AppSettings["URI_equipment_finder"]);

			tel_finder = GetCorrectURI(ConfigurationManager.AppSettings["URI_tel_finder"]);

			equipment_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_equipment_search"]);

			net_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_net_form"]);

			postphone_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_postphone_search"]);

			shipment_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_delivery_form"]);
			shipment_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_delivery_search"]);

			delivery_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_delivery_form"]);
			delivery_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_delivery_search"]);

			styles = ConfigurationManager.AppSettings["URI_styles"];
			styles_js = ConfigurationManager.AppSettings["URI_styles_js"];
			styles_cache = ConfigurationManager.AppSettings["URI_styles_cache"];

			setting_srv = ConfigurationManager.AppSettings["URI_setting_srv"];

			settings_form_location = ConfigurationManager.AppSettings["URI_settings_form_location"];
			settings_form_location_adv = ConfigurationManager.AppSettings["URI_settings_form_location_adv"];

			rpt_tradeSverka = ConfigurationManager.AppSettings["rpt_TradeSverka"];
			rpt_rwreestr = ConfigurationManager.AppSettings["rpt_RWReestr"];
			rpt_deliverySvodka = ConfigurationManager.AppSettings["rpt_DeliverySvodka"];
			rpt_tradeSverkaAgent = ConfigurationManager.AppSettings["rpt_TradeSverkaAgent"];
			rpt_tradeOborotka = ConfigurationManager.AppSettings["rpt_TradeOborotka"];
			rpt_tradeOborotkaDetail = ConfigurationManager.AppSettings["rpt_TradeOborotkaDetail"];

			report_srv = ConfigurationManager.AppSettings["URI_report_srv"];
			report = ConfigurationManager.AppSettings["URI_report"];

			styles_path = ConfigurationManager.AppSettings["URI_styles_path"];

			budgetline_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_budgetline_form"]);
			budgetline_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_budgetline_search"]);

			expenseitem_srv = ConfigurationManager.AppSettings["URI_expenseitem_srv"];
			expenseitem_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_expenseitem_form"]);
			expenseitem_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_expenseitem_search"]);

			dialer_form = ConfigurationManager.AppSettings["dialer_form"];

			export1s = GetCorrectURI(ConfigurationManager.AppSettings["URI_export"]);
			export1s_dir = GetCorrectURI(ConfigurationManager.AppSettings["URI_export_dir"]);

			proxy1s = ConfigurationManager.AppSettings["URI_proxy1s"]??"";

			powerUser = ConfigurationManager.AppSettings["PowerUser"];

			somiteknoId = ConfigurationManager.AppSettings["SomiteknoId"];
			balticId = ConfigurationManager.AppSettings["BalticId"];

			processing_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_processing_search"]);
			processing_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_processing_form"]);
			processing_srv = ConfigurationManager.AppSettings["URI_processing_srv"];
			person_resource_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_processing_srv"]);
			residences_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_residences_search"]);
			types_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_types_search"]);
			nalogType = ConfigurationManager.AppSettings["NalogType"];


			theme_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_theme_search"]);
			theme_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_theme_form"]);
			catalog_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_catalog_form"]);

			doc_makelink = GetCorrectURI(ConfigurationManager.AppSettings["doc_makelink"]);
			error_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_error_form"]);
			error_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_error_search"]);

			tree_strategy_search = GetCorrectURI(ConfigurationManager.AppSettings["URI_tree_strategy_search"]);
			employee_form = GetCorrectURI(ConfigurationManager.AppSettings["URI_employee_form"]);
		}

		public static string GetCorrectURI(string uri)
		{
			return String.IsNullOrEmpty(uri) ? "" : uri.Replace("kescorun:ie ", "");
		}

		/// <summary>
		///     Проверка наличия значения в файле конфигурации приложения (web.config)
		///     Значение проверяется в секции appSettings
		/// </summary>
		/// <param name="name">имя параметра</param>
		public static bool ConfigKeyExists(string name)
		{
			var collection = (NameValueCollection)ConfigurationManager.GetSection("appSettings");
			var res = collection.Get(name);
			return res != null;
		}

		public static string GetConnectionString(string server, string database)
		{
			return
			    string.Format("data source={0};initial catalog={1};integrated security=SSPI;Current Language=Russian;",
				server, database);
		}

		public static string UrlEvaluator(Match m)
		{
			return UrlEvaluator(m.Groups[1].Value);
		}

		public static string UrlEvaluator(string m)
		{
			return ConfigurationManager.AppSettings[m];
		}

		/// <summary>
		///     Преобразование региональных настроек к корпоративному формату
		/// </summary>
		/// <param name="ci">региональные настройки, подлежащие преобразованию</param>
		/// <returns>преобразованные региональные настройки</returns>
		public static CultureInfo ToCorporateCulture(CultureInfo ci)
		{
			var corporate = (CultureInfo)ci.Clone();

			corporate.NumberFormat.NumberNegativePattern =
			    GetNumberNegativePattern(ConfigurationManager.AppSettings["Culture.Number.NegativePattern"]);
			corporate.NumberFormat.NumberDecimalSeparator =
			    ConfigurationManager.AppSettings["Culture.Number.DecimalSeparator"];
			corporate.NumberFormat.NumberGroupSeparator =
			    ConfigurationManager.AppSettings["Culture.Number.GroupSeparator"];
			//corporate.NumberFormat.NumberGroupSizes = ConfigurationManager.AppSettings["Culture.Number.GroupSizes"]);
			corporate.NumberFormat.NumberDecimalDigits =
			    Int32.Parse(ConfigurationManager.AppSettings["Culture.Number.Decimals"]);

			corporate.NumberFormat.PercentNegativePattern =
			    GetPercentNegativePattern(ConfigurationManager.AppSettings["Culture.Percent.NegativePattern"]);
			corporate.NumberFormat.PercentPositivePattern =
			    GetPercentPositivePattern(ConfigurationManager.AppSettings["Culture.Percent.PositivePattern"]);
			corporate.NumberFormat.PercentDecimalSeparator =
			    ConfigurationManager.AppSettings["Culture.Percent.DecimalSeparator"];
			corporate.NumberFormat.PercentGroupSeparator =
			    ConfigurationManager.AppSettings["Culture.Percent.GroupSeparator"];
			//corporate.NumberFormat.PercentGroupSizes = ConfigurationManager.AppSettings["Culture.Percent.GroupSizes.ToArray<int>(new char[] { ',' }, s => Int32.Parse(s))"];
			corporate.NumberFormat.PercentDecimalDigits =
			    Int32.Parse(ConfigurationManager.AppSettings["Culture.Percent.Decimals"]);
			corporate.NumberFormat.PercentSymbol = ConfigurationManager.AppSettings["Culture.Percent.Symbol"];

			corporate.NumberFormat.CurrencyNegativePattern =
			    GetCurrencyNegativePattern(ConfigurationManager.AppSettings["Culture.Currency.NegativePattern"]);
			corporate.NumberFormat.CurrencyPositivePattern =
			    GetCurrencyPositivePattern(ConfigurationManager.AppSettings["Culture.Currency.PositivePattern"]);
			corporate.NumberFormat.CurrencyDecimalSeparator =
			    ConfigurationManager.AppSettings["Culture.Currency.DecimalSeparator"];
			corporate.NumberFormat.CurrencyGroupSeparator =
			    ConfigurationManager.AppSettings["Culture.Currency.GroupSeparator"];
			//corporate.NumberFormat.CurrencyGroupSizes = ConfigurationManager.AppSettings["Culture.Currency.GroupSizes.ToArray<int>(new char[] { ',' }, s => Int32.Parse(s))"];
			corporate.NumberFormat.CurrencyDecimalDigits =
			    Int32.Parse(ConfigurationManager.AppSettings["Culture.Currency.Decimals"]);
			corporate.NumberFormat.CurrencySymbol = ConfigurationManager.AppSettings["Culture.Currency.Symbol"];

			corporate.DateTimeFormat.DateSeparator =
			    ConfigurationManager.AppSettings["Culture.DateTime.DatePartsSeparator"];
			corporate.DateTimeFormat.TimeSeparator =
			    ConfigurationManager.AppSettings["Culture.DateTime.TimePartsSeparator"];
			corporate.DateTimeFormat.AMDesignator = ConfigurationManager.AppSettings["Culture.DateTime.AM"];
			corporate.DateTimeFormat.PMDesignator = ConfigurationManager.AppSettings["Culture.DateTime.PM"];

			corporate.DateTimeFormat.ShortDatePattern =
			    ConfigurationManager.AppSettings["Culture.DateTime.ShortDatePattern"];
			corporate.DateTimeFormat.LongDatePattern =
			    ConfigurationManager.AppSettings["Culture.DateTime.LongDatePattern"];
			corporate.DateTimeFormat.ShortTimePattern =
			    ConfigurationManager.AppSettings["Culture.DateTime.ShortTimePattern"];
			corporate.DateTimeFormat.LongTimePattern =
			    ConfigurationManager.AppSettings["Culture.DateTime.LongTimePattern"];
			corporate.DateTimeFormat.FullDateTimePattern =
			    ConfigurationManager.AppSettings["Culture.DateTime.FullDateTimePattern"];

			return corporate;
		}

		public static int GetNumberNegativePattern(string negativePattern)
		{
			var pattern = 1;
			switch (negativePattern)
			{
				case "(n)":
					pattern = 0;
					break;
				case "-n":
					pattern = 1;
					break;
				case "- n":
					pattern = 2;
					break;
				case "n-":
					pattern = 3;
					break;
				case "n -":
					pattern = 4;
					break;
			}
			return pattern;
		}

		public static int GetPercentPositivePattern(string negativePattern)
		{
			var pattern = -1;
			switch (negativePattern)
			{
				case "n %":
					pattern = 0;
					break;
				case "n%":
					pattern = 1;
					break;
				case "%n":
					pattern = 2;
					break;
				case "% n":
					pattern = 3;
					break;
			}
			return pattern;
		}

		public static int GetPercentNegativePattern(string negativePattern)
		{
			var pattern = -1;
			switch (negativePattern)
			{
				case "-n %":
					pattern = 0;
					break;
				case "-n%":
					pattern = 1;
					break;
				case "-%n":
					pattern = 2;
					break;
				case "%-n":
					pattern = 3;
					break;
				case "%n-":
					pattern = 4;
					break;
				case "n-%":
					pattern = 5;
					break;
				case "n%-":
					pattern = 6;
					break;
				case "-% n":
					pattern = 7;
					break;
				case "n %-":
					pattern = 8;
					break;
				case "% n-":
					pattern = 9;
					break;
				case "% -n":
					pattern = 10;
					break;
				case "n- %":
					pattern = 11;
					break;
			}
			return pattern;
		}

		public static int GetCurrencyPositivePattern(string negativePattern)
		{
			var pattern = -1;
			switch (negativePattern)
			{
				case "$n":
					pattern = 0;
					break;
				case "n$":
					pattern = 1;
					break;
				case "$ n":
					pattern = 2;
					break;
				case "n $":
					pattern = 3;
					break;
			}
			return pattern;
		}

		public static int GetCurrencyNegativePattern(string negativePattern)
		{
			var pattern = -1;
			switch (negativePattern)
			{
				case "($n)":
					pattern = 0;
					break;
				case "-$n":
					pattern = 1;
					break;
				case "$-n":
					pattern = 2;
					break;
				case "$n-":
					pattern = 3;
					break;
				case "(n$)":
					pattern = 4;
					break;
				case "-n$":
					pattern = 5;
					break;
				case "n-$":
					pattern = 6;
					break;
				case "n$-":
					pattern = 7;
					break;
				case "-n $":
					pattern = 8;
					break;
				case "-$ n":
					pattern = 9;
					break;
				case "n $-":
					pattern = 10;
					break;
				case "$ n-":
					pattern = 11;
					break;
				case "$ -n":
					pattern = 12;
					break;
				case "n- $":
					pattern = 13;
					break;
				case "($ n)":
					pattern = 14;
					break;
				case "(n $)":
					pattern = 15;
					break;
			}
			return pattern;
		}

		/// <summary>
		/// Построитель строки uri
		/// </summary>
		/// <param name="uri">Путь к форме</param>
		/// <param name="qparams">Коллекция параметров</param>
		/// <returns>URI с параметрами</returns>
		public static string UriBuilder(string uri, NameValueCollection qparams)
		{
			var sb = new StringBuilder();

			foreach (string key in qparams)
				sb.AppendFormat("{0}={1}{2}", key, HttpUtility.UrlDecode(qparams[key]), "&");

			if (qparams.Count > 0)
			{
				if (uri.Contains("?")) uri += "&";
				else uri += "?";
			}
			uri += sb.ToString().TrimEnd('&');

			return uri;
		}

		public static string AbsoluteUriByRequest(HttpRequest rq, string formName)
		{
			if (rq == null)
				return formName;

			if (formName.Contains("/"))
				return formName;
			var uri = rq.Url;

			var href = $"{uri.Scheme}:{((uri.Port != 80 && uri.Port != 443) ? uri.Port.ToString() : "")}//{uri.Authority}";

			for (int i = 0; i < uri.Segments.Length; i++)
			{
				if (uri.Segments[i].Contains("."))
					href += formName;

				else
					href += uri.Segments[i];
			}

			return href;
		} 
	}
}