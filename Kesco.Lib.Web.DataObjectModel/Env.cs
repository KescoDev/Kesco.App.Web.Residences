using System;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using System.Resources;
using System.Text;
using Kesco.Lib.Web.DataObjectModel.Business.V2._1s;
using Kesco.Lib.Web.DataObjectModel.Business.V2._SCALA;
using Kesco.Lib.Web.DataObjectModel.Business.V2.BProjects;
using Kesco.Lib.Web.DataObjectModel.Business.V2.BudgetLines;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Buh;
using Kesco.Lib.Web.DataObjectModel.Business.V2.CashFlowItems;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Errors;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs;
using Kesco.Lib.Web.DataObjectModel.Business.V2.expenseItems;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Themes;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Kesco.Lib.Web.DataObjectModel
{
	/// <summary>
	/// ќкружение в котором работает приложение
	/// </summary>
	public class Env
	{

        public static string Version => System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();

        //public static ConfigModule Config;
        public static ResourcesModule Resources;
		public static ThemesModule Themes;
		
		public static BProjectsModule BProjects;
        public static ErrorModule Errors;
		public static BudgetLineModule BLines;
		//	public static V2.Transactions.TransactionsModule Transactions;
		public static DocsModule Docs;
		public static PersonsModule Persons;
		public static ProcessingsModule Processings;
		public static CFIModule CashFlowItems;
		public static EIModule ExpenseItems;
		public static CorporateModule Corporate;
		public static BuhModule Buh;
		public static Kesco.Lib.Web.DBManager.DBModule Current;


		public static string[] Month = new string[12] {"€нварь", "февраль", "март", "апрель", "май", "июнь", "июль", "август", "сент€брь", "окт€брь", "но€брь", "декабрь",};
		public static string[] MonthRP = new string[12] {"€нвар€", "феврал€", "марта", "апрел€", "ма€", "июн€", "июл€", "августа", "сент€бр€", "окт€бр€", "но€бр€", "декабр€",};
		public static string[] MonthWhen = new string[12] {"€нваре", "феврале", "марте", "апреле", "мае", "июне", "июле", "августе", "сент€бре", "окт€бре", "но€бре", "декабре",};

#if ! CLEAR
		public static Kesco._1C.IInteropModule _1CInterop;
#endif

		public static _1sModule _1s;
		public static scalaModule _scala;
		//public static X _1s2 = null;


		public static Kesco.Lib.Web.DBManager.DBModule Processing;


		private static NameValueCollection configParameters = null;
		private static NameValueCollection resourcesParameters = null;
		private static NameValueCollection docsParameters = null;
		private static NameValueCollection personsParameters = null;
		private static NameValueCollection corporateParameters = null;
        private static NameValueCollection errorsParameters = null;
		private static NameValueCollection buhParameters = null;
		private static NameValueCollection moneyTrafficItemsParameters = null;
		private static NameValueCollection expenseItemsParameters = null;
		private static NameValueCollection themesParameters = null;
		
		private static NameValueCollection bProjectParameters = null;
		private static NameValueCollection bLinesParameters = null;

		private static NameValueCollection __1sParameters = null;

		public static bool HasAvaliblePhoneDevices(string clientname)
		{
			bool _ret = false;
			SqlConnection cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_user);
			cn.Open();
			SqlCommand cm = cn.CreateCommand();
			cm.CommandText = "EXEC sp_ƒоступные“елефоны @—етевое»м€";
			cm.Parameters.Add("@—етевое»м€", clientname);
			try
			{
				SqlDataReader dr = cm.ExecuteReader();
				_ret = dr.HasRows;
				dr.Close();
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				cn.Close();
			}
			return _ret;
		}

		public static int RusCurrencyID
		{
			get { return int.Parse(_RusCurrency); }
		}

		public static int RusAreaID
		{
			get { return int.Parse(_RusArea); }
		}

		public static string _RusArea
		{
			get { return PersonsParameters["rusArea"]; }
		}

		public static string _RusCurrency
		{
			get { return ResourcesParameters["rusCurrency"]; }
		}

		public static Currency RusCurrency
		{
			get { return _RusCurrency.Length > 0 ? new Currency(_RusCurrency) : null; }
		}

		public static string PersonsRoot
		{
			get
			{
				string url = PersonsParameters["person_search"];
				return url.Substring(0, url.LastIndexOf('/'));
			}
		}


		public static NameValueCollection CashFlowItemsParameters
		{
			get
			{
				if (moneyTrafficItemsParameters == null)
					moneyTrafficItemsParameters = CashFlowItems.GetParameters();
				return moneyTrafficItemsParameters;
			}
		}

		public static NameValueCollection ExpenseItemsParameters
		{
			get
			{
				if (expenseItemsParameters == null)
					expenseItemsParameters = ExpenseItems.GetParameters();
				return expenseItemsParameters;
			}
		}

		public static NameValueCollection ThemesParameters
		{
			get
			{
				if (themesParameters == null) themesParameters = Themes.GetParameters();
				return themesParameters;
			}
		}


		public static NameValueCollection BProjectParameters
		{
			get
			{
				if (bProjectParameters == null) bProjectParameters = BProjects.GetParameters();
				return bProjectParameters;
			}
		}

		public static NameValueCollection BudgetLineParameters
		{
			get
			{
				if (bLinesParameters == null) bLinesParameters = BLines.GetParameters();
				return bLinesParameters;
			}
		}

		public static NameValueCollection ConfigParameters
		{
			get
			{
				if (configParameters == null) configParameters = Kesco.Lib.Web.Config.Env.DBM_Config.GetParameters();
				return configParameters;
			}
		}

		public static NameValueCollection ResourcesParameters
		{
			get
			{
				if (resourcesParameters == null) resourcesParameters = Resources.GetParameters();
				return resourcesParameters;
			}
		}


		public static NameValueCollection DocsParameters
		{
			get
			{
				if (docsParameters == null) docsParameters = Docs.GetParameters();
				return docsParameters;
			}
		}

		public static NameValueCollection PersonsParameters
		{
			get
			{
				if (personsParameters == null) personsParameters = Persons.GetParameters();
				return personsParameters;
			}
		}


		public static NameValueCollection CorporateParameters
		{
			get
			{
				if (corporateParameters == null) corporateParameters = Corporate.GetParameters();
				return corporateParameters;
			}
		}

        public static NameValueCollection ErrorsParameters
        {
            get
            {
                if (errorsParameters == null) errorsParameters = Errors.GetParameters();
                return errorsParameters;
            }
        }

		public static NameValueCollection BuhParameters
		{
			get
			{
				if (buhParameters == null) buhParameters = Buh.GetParameters();
				return buhParameters;
			}
		}

		public static NameValueCollection _1sParameters
		{
			get
			{
				if (__1sParameters == null) __1sParameters = _1s.GetParameters();
				return __1sParameters;
			}
		}


		public static string GetConfigInfo()
		{
			StringBuilder b = new StringBuilder();
			if (Kesco.Lib.Web.Config.Env.DBM_Config != null) b.Append("\nConfig\n");
			Render(b, ConfigParameters);
			if (Resources != null) b.Append("\nResources\n");
			Render(b, ResourcesParameters);
			if (Docs != null) b.Append("\nDocs\n");
			Render(b, DocsParameters);
			if (Persons != null) b.Append("\nPersons\n");
			Render(b, PersonsParameters);
			if (Corporate != null) b.Append("\nCorporate\n");
			Render(b, CorporateParameters);
			if (Buh != null) b.Append("\nBuh\n");
			Render(b, BuhParameters);
			if (CashFlowItems != null) b.Append("\nCashFlowItems\n");
			Render(b, CashFlowItemsParameters);
			if (ExpenseItems != null) b.Append("\nExpenseItems\n");
			Render(b, ExpenseItemsParameters);
			if (Themes != null) b.Append("\nThemes\n");
			Render(b, ThemesParameters);
			
            if (Errors!=null)b.Append("\nErrors\n");
            Render(b, ErrorsParameters);

			if (BLines != null) b.Append("\nBLines\n");
			Render(b, BudgetLineParameters);
			if (_1s != null) b.Append("\n_1s\n");
			Render(b, _1sParameters);
			return b.ToString();
		}

		private static void Render(StringBuilder b, NameValueCollection col)
		{
			foreach (string key in col.AllKeys) b.Append(key + ":" + col[key] + "\n");
		}


		static Env()
		{
			ResourceManager mgr = new ResourceManager(typeof (AppStatusHandler));
			mgr.GetString("test", new CultureInfo("en"));
			mgr.GetString("test", new CultureInfo("ru"));
			mgr.GetString("test", new CultureInfo("et"));

			Current = new DBModule("data source=localhost;integrated security=SSPI;Current Language=Russian");
		}


	}

}