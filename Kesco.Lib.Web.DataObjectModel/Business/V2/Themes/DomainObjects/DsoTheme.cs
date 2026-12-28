using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Themes
{
	/// <summary>
	/// Summary description for UnitFilter.
	/// </summary>
	public class DsoTheme: Kesco.Lib.Web.DBManager.DSO 
	{
		#region Классы опций
		public class CatalogOption:FOptInt
		{

			public override void RenderSqlWhereClause()
			{
				FOptItem item= (FOptItem)items[0];//!!!
				ds.w.Write("T0.КодТемыЛица IN (SELECT КодТемыЛица FROM ТипыЛиц WHERE КодКаталога={0}) OR T0.КодТемыЛица=0",item.value);
			}
			
			public override void SaveToUrl(ref string url)
			{
				SaveToUrl2(ref url, ID);
			}


			public CatalogOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="каталог ";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More;
			}
		}
	
		public class IDsOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодТемыЛица");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="код темы лица";

				flags=FOptFlags.MatchAnyItem;
				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.Inverse;
				itemFlagsDefault=FOptItemFlags.Equals;
				itemFlagsMask=FOptItemFlags.Equals|FOptItemFlags.Less|FOptItemFlags.More;
			}
		}

		public class SearchTextOption:FOptText
		{

			bool checkID = false;
			int wordsCount;
			const int maxWordsCount = 5;
			string[] sepwords = new string[maxWordsCount];

			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.ТемаЛица");
			}

			public override bool RenderSqlPrepClause()
			{
				MatchCollection m = wordPattern.Matches(Text);
				
				for(wordsCount=0;wordsCount<m.Count&&wordsCount<maxWordsCount;wordsCount++)
					sepwords[wordsCount]=m[wordsCount].Value;

				checkID = wordsCount==1 && Regex.IsMatch(sepwords[0],"^\\d{1,6}$");
				return base.RenderSqlPrepClause ();
			}

			public override void RenderSqlWhereClause()
			{
				if(checkID) ds.w.Write("\n(T0.КодТемыЛица = {0} OR ", sepwords[0]);
				base.RenderSqlWhereClause ();
				if(checkID) ds.w.Write(")");
			}



			

			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="Тема лица похожа на ...";

				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
			}
		}
		#endregion

		CatalogOption catId;
		IDsOption ids;
		SearchTextOption searchText;
		public bool includeAllThemes = false;

		public CatalogOption CatId
		{
			get{return catId;}
		}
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
			w.WriteLine(" * FROM {0} T0",includeAllThemes?"(SELECT КодТемыЛица, ТемаЛица FROM vwТемыЛиц UNION SELECT 0 КодТемыЛица, '<Все типы>' ТемаЛица)":"vwТемыЛиц");
		}


		public override string GetID(System.Data.DataRow row)
		{
			return row["КодТемыЛица"].ToString();
		}
		public override string GetName(System.Data.DataRow row)
		{
	
			return row.IsNull("ТемаЛица")?"":(string)row["ТемаЛица"];
		}


		
		public DsoTheme():base(Kesco.Lib.Web.DataObjectModel.Env.Themes)
		{
			ids = new IDsOption(this,"id");
			searchText = new SearchTextOption(this,"search");
			catId = new CatalogOption(this,"catid");
		}
	}
}
