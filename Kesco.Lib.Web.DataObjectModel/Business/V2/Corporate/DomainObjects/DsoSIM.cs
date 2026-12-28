using System.Data;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoSIM : Kesco.Lib.Web.DBManager.DSO
	{
		#region OptionClasses

		public class SearchTextOption : FOptText
		{
			public override bool RenderSqlPrepClause()
			{
				if (!base.RenderSqlPrepClause() ||
					Text.Equals("")
					) return false;

				if (!Regex.IsMatch(Text, "^\\d+$"))
					ds.w.Write(@"
		declare @ter nvarchar(100)
		SET @ter=dbo.fn_ReplaceRusLat(dbo.fn_ReplaceKeySymbols(N'{0}'))
		", SqlEscape(Text));

				return true;
			}


			public override void RenderSqlWhereClause()
			{
				if (Regex.IsMatch(Text, "^\\d+$")) //если только цифры то ищем по телефонному номеру
					ds.w.Write(@"
						(
							T0.НомерТелефона like '%{0}%'
						)", SqlEscape(Text));
				else
					ds.w.Write(@"
						(
							(dbo.fn_ReplaceRusLat(Сотрудники.ФИО) LIKE '%'+@ter+'%')
						)");
			}


			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base(filter, id)
			{
				description = "номер телефона";
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class EmployeeIDOption : FOpt
		{
			private string employeeID;

			public string EmployeeID
			{
				get { return employeeID; }
				set { employeeID = value; }
			}

			#region SQL

			public override bool RenderSqlPrepClause()
			{
				if (!base.RenderSqlPrepClause())
					return false;

				if (employeeID == "")
					return false;

				return true;
			}


			public override void RenderSqlWhereClause()
			{
				ds.w.Write("vwОборудованиеСотрудников.КодСотрудника = {0}", employeeID);
			}

			#endregion

			public EmployeeIDOption(Kesco.Lib.Web.DBManager.DSO filter, string id) : base(filter, id)
			{
				this.employeeID = "";
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}

		#endregion

		private SearchTextOption searchText;
		private EmployeeIDOption employeeID;


		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

		public EmployeeIDOption EmployeeID
		{
			get { return employeeID; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");

			if (maxRecords > 0)
				w.Write(" TOP {0}", startRecord + maxRecords);

			w.Write(@" T0.*, Сотрудники.ФИО, Сотрудники.FIO FROM vwSIMКарты T0
						INNER JOIN vwОборудованиеСотрудников ON T0.КодОборудования = vwОборудованиеСотрудников.КодОборудования LEFT JOIN
						Сотрудники ON vwОборудованиеСотрудников.КодСотрудника = Сотрудники.КодСотрудника ");
		}


		public bool IsRusLocal
		{
			get
			{
				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();

				if (p._CurrentEmployee.Length == 0 || p.CurrentEmployee.Unavailable)
					return false;

				return p.CurrentEmployee._Language.Equals("ru");
			}
		}


		public override string GetID(DataRow row)
		{
			return row["НомерТелефона"].ToString();
		}


		public override string GetName(DataRow row)
		{
			string str = IsRusLocal ? (row["НомерТелефона"].ToString() + " " + row["ФИО"].ToString()) : (row["НомерТелефона"].ToString() + " " + row["FIO"].ToString());

			return str;
		}


		public DsoSIM() : base(Env.Corporate)
		{
			searchText = new SearchTextOption(this, "search");
			employeeID = new EmployeeIDOption(this, "employeeID");
		}
	}
}