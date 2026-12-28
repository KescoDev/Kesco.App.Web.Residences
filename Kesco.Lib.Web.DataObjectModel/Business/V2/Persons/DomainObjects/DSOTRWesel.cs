using System;
using System.Data.SqlClient;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;
using System.Text;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Persons
{

	public class DSOTRWesel: Kesco.Lib.Web.DBManager.DSO 
	{
		#region классы опций
		public class IDsOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодТранспортногоУзла");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="код транспортного узла";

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
				ds.w.Write(" (CASE WHEN T0.КодВидаТранспорта=1 THEN RIGHT((T0.КодТранспортногоУзла+1000000),6) ELSE CONVERT(varchar,T0.КодТранспортногоУзла) END) + ' '+T0.НазваниеRL");
			}

			
			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Транспортный узел";
				rl=true;
				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed;
			}
		}

		public class TypeOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодВидаТранспорта");
			}
		
			string id2 = "trweselType";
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


			
			
			public TypeOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Тип транспортного узла";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}	
		public class RWOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодЖелезнойДороги");
			}
		
			string id2 = "trweselRW";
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


			
			
			public RWOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="железная дорога";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}	
		public class AreaOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодТерритории");
			}
		
			string id2 = "trweselArea";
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


			
			
			public AreaOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="территория";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}

		}	
		public class PogranPerehodOption:FOpt
		{
			
			public override void RenderSqlWhereClause()
			{
				if(Inverse) ds.w.Write(" NOT");
				ds.w.Write(" T0.ПогранПереход=1");
			}
			
			
			public PogranPerehodOption(Kesco.Lib.Web.DBManager.DSO  dso, string id):base(dso,id)
			{
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
			}
		}


		#endregion


		IDsOption ids;
		SearchTextOption searchText;
		TypeOption type;
		RWOption rw;
		AreaOption area;
		PogranPerehodOption pogranPerehod;

		
		public IDsOption IDs
		{
			get{return ids;}
		}
		public SearchTextOption SearchText
		{
			get{return searchText;}
		}

		public TypeOption Type
		{
			get{return type;}
		}
		public RWOption RW
		{
			get{return rw;}
		}
		public AreaOption Area
		{
			get{return area;}
		}
		public PogranPerehodOption PogranPerehod
		{
			get{return pogranPerehod;}
		}



		
		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
			w.WriteLine(" * FROM ТранспортныеУзлы T0");
		}
		public override string GetID(System.Data.DataRow row)
		{
			return row["КодТранспортногоУзла"].ToString();
		}

		public override string GetName(System.Data.DataRow row)
		{			
			StringBuilder b = new StringBuilder();
			if (row["КодВидаТранспорта"].Equals(1))
				b.Append("["+(string)row["КодТранспортногоУзла"].ToString()+"] "+(string)row["Название"]);
			else
				b.Append((string)row["Название"]);
			return b.ToString();
		}

		public string GetType(DataRow row)
		{
			return row.IsNull("КодВидаТранспорта")?"":row["КодВидаТранспорта"].ToString();
		}
		
		public string GetRW(DataRow row)
		{
			return row.IsNull("КодЖелезнойДороги")?"":row["КодЖелезнойДороги"].ToString();
		}

		public string GetArea(DataRow row)
		{
			return row.IsNull("КодТерритории")?"":row["КодТерритории"].ToString();
		}

		
		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(GetSqlCommand().CommandText,dt);
			return dt;
		}


		public DSOTRWesel():base(Kesco.Lib.Web.DataObjectModel.Env.Persons)
		{
			ids=new IDsOption(this,"id");
			searchText = new SearchTextOption(this,"Search");
			
			type = new TypeOption(this,"Type");
			rw = new RWOption(this,"RW");
			area = new AreaOption(this,"Area");
			pogranPerehod = new PogranPerehodOption(this,"PogranPerehod");
		
		}
	}
}
