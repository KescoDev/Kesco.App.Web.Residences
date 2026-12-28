using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	/// <summary>
	/// Summary description for DsoTypes.
	/// </summary>
	public class DsoTypes: Kesco.Lib.Web.DBManager.DSO 
	{
		#region OptionClasses
		public class IDsOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0. од“ипаЋица");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="код типа лица";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More;
			}
		}
	
		public class SearchTextOption:FOptText
		{
			
			public override bool RenderSqlPrepClause()
			{
				if(!base.RenderSqlPrepClause()||
					Text.Equals("")
					) return false;
				
				if (!Regex.IsMatch(Text,"^\\d+$"))
					ds.w.Write(@"
		declare @ter nvarchar(100)
		SET @ter=»нвентаризаци€.dbo.fn_ReplaceRusLat(»нвентаризаци€.dbo.fn_ReplaceKeySymbols(N'{0}'))
		",SqlEscape(Text));

				return true;
			}

			public override void RenderSqlWhereClause()
			{
				if (Regex.IsMatch(Text,"^\\d+$"))
					ds.w.Write(@"
						(							
							T0. од“ипаЋица={0} 
						)",SqlEscape(Text));
				else
					ds.w.Write(@"
						(
							(»нвентаризаци€.dbo.fn_ReplaceRusLat(T0.“ипЋица) LIKE @ter+'%') 							
						)");
			}


			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="–оль";

				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
			}
		}
		
		#endregion

		IDsOption ids;
		SearchTextOption searchText;


		public IDsOption IDs
		{
			get{return ids;}
		}
		public SearchTextOption SearchText
		{
			get{return searchText;}
		}

		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
			w.WriteLine(@" * FROM (
SELECT     dbo.vw“ипыЋиц—отрудника. од“ипаЋица, dbo. аталоги. аталог+'/'+dbo.vw“емыЋиц.“емаЋица “ипЋица
FROM         dbo.vw“ипыЋиц—отрудника INNER JOIN
                      dbo. аталоги ON dbo.vw“ипыЋиц—отрудника. од аталога = dbo. аталоги. од аталога INNER JOIN
                      dbo.vw“емыЋиц ON dbo.vw“ипыЋиц—отрудника. од“емыЋица = dbo.vw“емыЋиц. од“емыЋица
) T0");
		}
		
		public override string GetID(System.Data.DataRow row)
		{
			return row[" од“ипаЋица"].ToString();
		}

		public override string GetName(System.Data.DataRow row)
		{
			return row.IsNull("“ипЋица")?"":(string)row["“ипЋица"];
		}


		public DsoTypes():base(Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ids = new IDsOption(this,"id");
			searchText = new SearchTextOption(this,"search");
			searchText = new SearchTextOption(this,"search");
		}
	}
}
