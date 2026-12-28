using System;
using System.Data.SqlClient;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;
using System.Text;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{
	/// <summary>
	/// Summary description for DsoPersonSubDivision.
	/// </summary>
	public class DsoPersonSubDivision: Kesco.Lib.Web.DBManager.DSO 
	{

		#region классы опций
		public class IDsOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодПодразделенияЛица");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="код подразделения";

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
				ds.w.Write("T0.Подразделение");
			}

			
			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Подразделение";

				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed;
			}
		}
	
		public class PersonIDOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодЛица");
			}


			string id2 = "storeSubDiv";
			public override void GetIDs(string[] ids, ref int i)
			{
				base.GetIDs (ids, ref i);
				ids[i++]=id2;
			}
			public override void SaveToUrl(ref string url)
			{
				base.SaveToUrl (ref url);
				SaveToUrl2(ref url, id2);
			}
			public override void LoadFromUrl(string url)
			{
				base.LoadFromUrl (url);
				if(!Enabled) LoadFromUrl2(url,id2);
			}



			public PersonIDOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Лицо";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}
		
		#endregion

		IDsOption ids;
		SearchTextOption searchText;
		PersonIDOption personid;
	
		public IDsOption IDs
		{
			get{return ids;}
		}
		public SearchTextOption SearchText
		{
			get{return searchText;}
		}
		public PersonIDOption PersonID
		{
			get{return personid;}
		}
	


		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
			w.WriteLine(@" * FROM vwПодразделенияЛиц T0 ");
		}


		public override string GetID(System.Data.DataRow row)
		{
			return row["КодПодразделенияЛица"].ToString();
		}
		public override string GetName(System.Data.DataRow row)
		{
			
			StringBuilder b = new StringBuilder();
			b.Append((string)row["Подразделение"]);	
			return b.ToString();
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(GetSqlCommand().CommandText,dt);
			return dt;
		}

		public DsoPersonSubDivision():base(Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ids=new IDsOption(this,"id");
			searchText = new SearchTextOption(this,"Search");			
			personid = new PersonIDOption(this,"PersonID");//,"КодРесурса"
			
		}
	}
}
