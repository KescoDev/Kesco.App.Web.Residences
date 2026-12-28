using System.Data;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;


namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Docs
{
	public class DSODictionary1S : Kesco.Lib.Web.DBManager.DSO
	{
		#region OptionClasses

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.Код" );
			}

			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "КодСправочника";
                IsChar = true;
				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		public class SearchTextOption : FOptText
		{
            public override bool RenderSqlPrepClause()
            {
                if (!base.RenderSqlPrepClause() ||
                    Text.Equals("")
                    ) return false;

                if (!Regex.IsMatch(Text, "^\\d+$"))
                    ds.w.Write(@"
DECLARE @txt nvarchar(1000)
SET @txt= ' ' + Инвентаризация.dbo.fn_ReplaceRusLat(Инвентаризация.dbo.fn_SplitWords(N'{0}'))
		", SqlEscape(Text));

                return true;
            }

		    public override void RenderSqlWhereClause()
		    {
		       // if (Text.Equals("")) return;
		        ds.w.Write(@" ((' ' + Инвентаризация.dbo.fn_ReplaceRusLat(Инвентаризация.dbo.fn_SplitWords(T0.Название))) LIKE '%' + @txt +'%' )
");
		    }

            //protected override void RenderSqlLValue()
            //{
            //    ds.w.Write(" Инвентаризация.dbo.fn_ReplaceRusLat(Инвентаризация.dbo.fn_SplitWords(T0.Название))");
            //}
    
			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "Название";
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.WordsContain;
			}
		}

		#endregion

		private V2._1s.Types1S Type;
		private IDsOption ids;
		private SearchTextOption searchText;


		public IDsOption IDs
		{
			get { return ids; }
		}

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( @"
SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( " * FROM {0} T0", Type._Vid );

		}


		public override string GetID( System.Data.DataRow row )
		{
			return row[ "Код" ].ToString().Replace( " ", "" );
		}


		public override string GetName( System.Data.DataRow row )
		{
			return row[ "Название" ].ToString();
		}


		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			//Kesco.Lib.Web.DataObjectModel.Env.Buh.Find(GetSqlCommand().CommandText,dt);
			module.Find( GetSqlCommand().CommandText, dt );
			return dt;
		}


		public DSODictionary1S( string type, string buhID ) : base( ( new PersonBuh( buhID,  PersonBuh.TypeConfiguration.Бухгалтерия ) ).DBServerConnectionString )
		{
			Type = new V2._1s.Types1S( type );
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "Search" );
		}
	}
}