using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoSharedFolder : Kesco.Lib.Web.DBManager.DSO
	{
		#region OptionClasses

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодОбщейПапки" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код общей папки";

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
				if( !base.RenderSqlPrepClause() ||
					Text.Equals( "" )
					) return false;

				if( !Regex.IsMatch( Text, "^\\d+$" ) )
					ds.w.Write( @"
		declare @ter nvarchar(100)
		SET @ter=dbo.fn_ReplaceRusLat(dbo.fn_ReplaceKeySymbols(N'{0}'))
		", SqlEscape( Text ) );

				return true;
			}


			public override void RenderSqlWhereClause()
			{
				if( Regex.IsMatch( Text, "^\\d+$" ) )
					ds.w.Write( @"
						(
							T0.КодОбщейПапки={0}
						)", SqlEscape( Text ) );
				else
					ds.w.Write( @"
						(
							(dbo.fn_ReplaceRusLat(T0.ОбщаяПапка) LIKE @ter+'%')
						)" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Общая папка";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}

		#endregion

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


		public override string GetID( System.Data.DataRow row )
		{
			return row[ "КодОбщейПапки" ].ToString();
		}


		public override string GetName( System.Data.DataRow row )
		{
			return row.IsNull( "ОбщаяПапка" ) ? "" : (string) row[ "ОбщаяПапка" ];
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( " * FROM ОбщиеПапки T0" );
		}


		public DsoSharedFolder() : base( Kesco.Lib.Web.DataObjectModel.Env.Corporate )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
		}
	}
}