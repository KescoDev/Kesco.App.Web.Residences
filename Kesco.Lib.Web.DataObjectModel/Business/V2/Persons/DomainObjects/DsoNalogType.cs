using System;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	/// <summary>
	/// Summary description for DsoNalogType.
	/// </summary>
	public class DsoNalogType: Kesco.Lib.Web.DBManager.DSO 
	{
		public class IDsOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодВидаНалога");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="код вида налога";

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
				ds.w.Write("T0.ВидНалога");
			}

			
			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Склад";

				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed;
			}
		}
		
		public class ESNOption:FOpt
		{
			public override void RenderSqlWhereClause()
			{
				if(Inverse) ds.w.Write(" ВГруппеЕСН=0");
				else ds.w.Write(" ВГруппеЕСН=1");
			}

			
			
			public ESNOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Склад";
				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
			}
		}
		
		
		IDsOption ids;
		SearchTextOption searchText;
		ESNOption esn;

		public IDsOption IDs				{get {return ids;}}
		public ESNOption Esn				{get {return esn;}}
		public SearchTextOption SearchText	{get {return searchText;}}



		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
			w.Write(" * FROM ВидыНалогов T0");
		}




		public DsoNalogType():base(Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ids=new IDsOption(this,"id");
			searchText = new SearchTextOption(this,"Search");
			esn = new ESNOption(this,"esn");
		}
	}
}
