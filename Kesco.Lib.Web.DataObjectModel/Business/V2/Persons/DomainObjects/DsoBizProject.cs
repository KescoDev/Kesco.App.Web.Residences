using System;
using System.Data.SqlClient;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;
using System.Text;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	public class DsoBizProject: Kesco.Lib.Web.DBManager.DSO 
	{
		public class IDsOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодБизнесПроекта");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="код бизнес-проекта налога";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More;
			}
		}
		
		public class SearchTextOption:FOptText
		{
			
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.БизнесПроект");
			}

			
			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Бизнес-проект";

				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed;
			}
		}
		
		
		
		
		IDsOption ids;
		SearchTextOption searchText;


		public IDsOption IDs				{get {return ids;}}
		public SearchTextOption SearchText	{get {return searchText;}}



		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
			w.Write(" * FROM vwБизнесПроекты T0");
		}

		protected override void RenderSqlOrderByClause()
		{
			w.Write("\nORDER BY L");
		}



		public DsoBizProject():base(Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ids=new IDsOption(this,"id");
			searchText = new SearchTextOption(this,"Search");
			
		}
	}
}
