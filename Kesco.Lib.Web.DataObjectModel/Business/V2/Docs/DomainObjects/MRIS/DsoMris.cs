using System;
using System.Collections;
using System.Data.SqlClient;
using System.IO;
using System.Xml;
using System.Data;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	
	public class DsoMris: Kesco.Lib.Web.DBManager.DSO 
	{

		#region классы опций
		public class IDsOption : FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодДвиженияНаСкладе");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="КодДвиженияНаСкладе";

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
				ds.w.Write("T0.РесурсРус +' '+ T0.РесурсЛат");
			}

			
			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="РесурсРус";
				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed;
			}
		}

	
		public class MrisDocOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодДокумента");
			}

		
			public MrisDocOption(Kesco.Lib.Web.DBManager.DSO  ds,string id):base(ds,id)
			{
				description="Документ движения на складе";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.None;
			}
		}
		
			
		
		#endregion


		IDsOption ids;
		SearchTextOption searchText;
		MrisDocOption mrisDoc;


		public IDsOption IDs
		{
			get{return ids;}
		}
		public SearchTextOption SearchText
		{
			get{return searchText;}
		}
	
		public MrisDocOption MrisDoc
		{
			get{return mrisDoc;}
		}
		
	
	
		public override string GetID(System.Data.DataRow row)
		{
			return row["КодДвиженияНаСкладе"].ToString();
		}
		public override string GetName(System.Data.DataRow row)
		{			            
			return (string)row["РесурсРус"] + " ["+((double)row["Количество"]).ToString("N3")+"]";
		}

		protected override void RenderSqlSelectClause()
		{
			w.Write("SELECT");
			if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
			w.WriteLine(@" 	T0.КодДвиженияНаСкладе,
	T0.КодДокумента,
	T2.ТипДокумента + CASE WHEN RTRIM(LTRIM(T1.НомерДокумента))='' THEN '' ELSE ' № ' + T1.НомерДокумента END + ' от ' + CONVERT(varchar,T1.ДатаДокумента,104) Документ,
	T0.КодРесурса,
	T3.РесурсРус,
	T3.РесурсЛат,
	T0.Количество
FROM dbo.vwДвиженияНаСкладах T0 (nolock)
	INNER JOIN dbo.vwДокументы T1 (nolock) ON T0.КодДокумента=T1.КодДокумента
	INNER JOIN ТипыДокументов T2 ON T1.КодТипаДокумента=T2.КодТипаДокумента
	INNER JOIN Справочники.dbo.Ресурсы T3 (nolock) ON T0.КодРесурса=T3.КодРесурса
");
		}

		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(GetSqlCommand().CommandText,dt);
			return dt;
		}

		public DsoMris():base(Kesco.Lib.Web.DataObjectModel.Env.Docs)
		{
			ids=new IDsOption(this,"id");
			searchText = new SearchTextOption(this,"Search");
			mrisDoc = new  MrisDocOption(this,"MrisDoc");
		}

	}
}
