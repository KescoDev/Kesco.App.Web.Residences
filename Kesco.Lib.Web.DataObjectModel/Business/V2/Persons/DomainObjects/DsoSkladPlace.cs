using System;
using System.Data.SqlClient;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;
using System.Text;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	/// <summary>
	/// Summary description for DcoSkladPlace.
	/// </summary>
	public class DsoSkladPlace: Kesco.Lib.Web.DBManager.DSO 
	{

		#region классы опций
		public class IDsOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодМестаХранения");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="код места хранения";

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
				ds.w.Write("T0.МестоХранения");
			}

			
			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Место хранения";

				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed;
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
			w.WriteLine(@" * FROM МестаХранения T0 ");
		}


		public override string GetID(System.Data.DataRow row)
		{
			return row["КодМестаХранения"].ToString();
		}
		public override string GetName(System.Data.DataRow row)
		{
			
			StringBuilder b = new StringBuilder();
			b.Append((string)row["МестоХранения"]);	
			return b.ToString();
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(GetSqlCommand().CommandText,dt);
			return dt;
		}

		public DsoSkladPlace():base(Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ids=new IDsOption(this,"id");
			searchText = new SearchTextOption(this,"Search");
		}
	}
}
