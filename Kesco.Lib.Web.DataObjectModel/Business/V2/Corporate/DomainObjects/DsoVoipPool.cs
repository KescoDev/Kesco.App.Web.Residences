using System.Data;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoVoipPool : DSO
	{
		#region OptionClasses

		public class IDsOption : FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("КодПулаТелефонов");
			}


			public IDsOption(DSO filter, string id) : base(filter, id)
			{
				description = "код пула";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}

		public class SearchTextOption : FOptText
		{
			public override bool RenderSqlPrepClause()
			{
				if (!base.RenderSqlPrepClause() ||
					Text.Equals("")
					) return false;

				ds.w.Write(@"
		DECLARE @txt nvarchar(100) = N'{0}'
",  SqlEscape(Text));

				if (!Regex.IsMatch(Text, " ^\\d+$"))
					ds.w.Write(@"
		SET @txt = dbo.fn_ReplaceKeySymbols(@txt)
");
				return true;
			}


			public override void RenderSqlWhereClause()
			{
				ds.w.Write("ПулТелефона LIKE '%' + @txt+'%'");
			}


			public SearchTextOption(DSO filter, string id) : base(filter, id)
			{
				description = "Пул";
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		public IDsOption IDs { get { return ids; } }

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if (maxRecords > 0) w.Write(" TOP {0}", startRecord + maxRecords);

			w.WriteLine(@" КодПулаТелефонов, ПулТелефона FROM vwПулыТелефонов");
		}

		public override string GetID(DataRow row)
		{
			return row["КодПулаТелефонов"].ToString();
		}

		public override string GetName(DataRow row)
		{
			return row.IsNull("ПулТелефона") ? "" : (string)row["ПулТелефона"];
		}

		public DsoVoipPool() : base(Env.Corporate)
		{
			ids = new IDsOption(this, "id");
			searchText = new SearchTextOption(this, "search");
		}
	}
}