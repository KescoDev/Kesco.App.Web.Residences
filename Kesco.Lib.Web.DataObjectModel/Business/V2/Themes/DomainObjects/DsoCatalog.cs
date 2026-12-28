using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Themes
{
	/// <summary>
	/// Summary description for DsoCatalog.
	/// </summary>
	public class DsoCatalog: Kesco.Lib.Web.DBManager.DSO 
	{
		SearchTextOption searchText;
		IDsOption ids;
		public bool includeAllCatalogs = false;

		public class IDsOption:FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.КодКаталога");
			}


			public IDsOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="код каталога";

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
			const int maxWordsCount = 2;
			string[] sepwords = new string[maxWordsCount];


			protected override void RenderSqlLValue()
			{
				ds.w.Write("T0.Каталог");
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
				if(checkID) ds.w.Write("\n(T0.КодКаталога = {0} OR ", sepwords[0]);
				base.RenderSqlWhereClause ();
				if(checkID) ds.w.Write(")");
			}


			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
			{
				description="Каталог похож на ...";

				flagsMask=FOptFlags.Enabled|FOptFlags.Fixed;
			}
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
			w.WriteLine(" * FROM {0} T0",includeAllCatalogs?"(SELECT КодКаталога, Каталог FROM vwКаталоги UNION SELECT 0 КодКаталога, '<Все каталоги>' Каталог)":"vwКаталоги");
		}


		public override string GetID(System.Data.DataRow row)
		{
			return row["КодКаталога"].ToString();
		}
		public override string GetName(System.Data.DataRow row)
		{
	
			return row.IsNull("Каталог")?"":(string)row["Каталог"];
		}


		
		public DsoCatalog():base(Kesco.Lib.Web.DataObjectModel.Env.Themes)
		{
					ids = new IDsOption(this,"id");
					searchText = new SearchTextOption(this,"search");
			//		catId = new CatalogOption(this,"catid");
		}
	}
}
