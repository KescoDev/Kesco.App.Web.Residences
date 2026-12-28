using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoEquipmentInv : Kesco.Lib.Web.DBManager.DSO
	{
		#region OptionClasses

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0. одќборудовани€" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код оборудовани€";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}


		public class SearchTextOption : FOptText
		{
			public override bool RenderSqlPrepClause()
			{
				if( !base.RenderSqlPrepClause() ||
					Text.Equals( "" )
					) return false;

				//if (!Regex.IsMatch(Text,"^\\d+$"))
				ds.w.Write( @"
		declare @ter nvarchar(100)
		SET @ter=dbo.fn_ReplaceKeySymbols(N'{0}')
		", SqlEscape( Text.Trim() ) );

				return true;
			}


			public override void RenderSqlWhereClause()
			{
				ds.w.Write( "(SN LIKE '%'+@ter+'%'" );
				ds.w.Write( " OR »нвентарныйЌомер LIKE '%'+@ter+'%'" );
				if( Regex.IsMatch( Text, "^\\d+$" ) )
					ds.w.Write( " OR T0. одќборудовани€=" + Text );
				ds.w.Write( ")" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "ћодель";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}

		}


		public class TypeOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0. од“ипаќборудовани€" );
			}


			private string id2 = "CodeType";


			public override void GetIDs( string[] ids, ref int i )
			{
				base.GetIDs( ids, ref i );
				ids[ i++ ] = id2;
			}


			public override void SaveToUrl( ref string url )
			{
				base.SaveToUrl( ref url );
				SaveToUrl2( ref url, id2 );
			}


			public override void LoadFromUrl( string url )
			{
				base.LoadFromUrl( url );
				if( !Enabled ) LoadFromUrl2( url, id2 );
			}


			public TypeOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "код типа оборудовани€"; //(нигде не используетс€)

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		private TypeOption type;

		public TypeOption Type
		{
			get { return type; }
		}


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
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( @" T0. одќборудовани€, T0.SN, ќборудованиеЅух”чета.»нвентарныйЌомер
FROM vwќборудование T0 (nolock)
INNER JOIN ќборудованиеЅух”чета (nolock) ON T0. одќборудовани€ = ќборудованиеЅух”чета. одќборудовани€" );
		}


		public override void RenderSqlWhereClauseEx( System.IO.StringWriter w )
		{
			w.Write( "ќборудованиеЅух”чета.ƒо IS NULL AND T0.—писано IS NULL" );
		}


		public override string GetID( System.Data.DataRow row )
		{
			return row[ " одќборудовани€" ].ToString();
		}


		public override string GetName( System.Data.DataRow row )
		{
			SqlCommand cmd = new SqlCommand( "SELECT ћодельќборудовани€ FROM vwќборудование—отрудников WHERE  одќборудовани€=" + row[ " одќборудовани€" ] );
			DataTable tbl = new DataTable();
			Env.Corporate.Find( cmd, tbl );

			if( tbl.Rows.Count > 0 )
				return tbl.Rows[ 0 ][ 0 ].ToString();
			return "#" + row[ " одќборудовани€" ];
		}


		public DsoEquipmentInv() : base( Kesco.Lib.Web.DataObjectModel.Env.Corporate )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
			type = new TypeOption( this, "type" );
		}
	}
}