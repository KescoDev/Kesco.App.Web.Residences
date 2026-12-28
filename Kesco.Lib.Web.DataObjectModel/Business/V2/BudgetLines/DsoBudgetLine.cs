using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.BudgetLines
{
	public class DsoBudgetLine : Kesco.Lib.Web.DBManager.DSO
	{
		private SearchTextOption searchText;
		private IDsOption ids;
		private RootOption root;
		public bool includeAllBLines = false;


		public class RootOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private string id2 = "bLineRoot";

			private int GetItemRenderAlgorithm( FOptItem item )
			{
/*
Null
	ChildOf
		DirectChildOf
			Equals  
	0	0	0	ошибка
	0	0	1	(1) КодРесурса=X
	0	1	0	(2) Parent=X
	0	1	1	(3) Parent=X OR КодРесурса=X
	1	0	0	(4) RootL<L AND RootR<R
	1	0	1	(5) RootL<=L AND RootR<=R
	1	1	0	(4) RootL<L AND RootR<R		 т.к. ChildOf является более общим, чем DirectChildOf
	1	1	1	(5) RootL<=L AND RootR<=R	

1	0	0	0	ошибка
1	0	0	1	ошибка
1	0	1	0	(6) Parent=NULL
1	0	1	1	(6) Parent=NULL
1	1	0	0	без ограничений
1	1	0	1	без ограничений
1	1	1	0	без ограничений
1	1	1	1	без ограничений
*/
				switch( item.flags )
				{
					case FOptItemFlags.IsNull | FOptItemFlags.DirectChildOf:
						return 6;
					case FOptItemFlags.Equals:
						return 1;
					case FOptItemFlags.DirectChildOf:
						return 2;
					case FOptItemFlags.Equals | FOptItemFlags.DirectChildOf:
						return 3;
					case FOptItemFlags.ChildOf:
						return 4;
					case FOptItemFlags.Equals | FOptItemFlags.ChildOf:
						return 5;
				}
				return -1;
			}


			public override bool RenderSqlPrepClause()
			{
				if( items.Count != 1 ) return false;
				FOptItem item = (FOptItem) items[ 0 ];

				bool isNull = ( ( item.flags & FOptItemFlags.IsNull ) == FOptItemFlags.IsNull );
				if( !isNull && !Regex.IsMatch( item.value, "^\\d+$" ) ) return false;

				switch( GetItemRenderAlgorithm( item ) )
				{
					case 1:
					case 2:
					case 3:
					case 6:

						break;
					case 4:
					case 5:
						ds.w.WriteLine( "DECLARE @RootL int, @RootR int" );
						ds.w.WriteLine( "SELECT @RootL=L, @RootR=R FROM vwСтатьиБюджета #WHERE КодСтатьиБюджета={0}", item.value );
						break;

					default:
						return false;
				}
				return true;
			}


			public override void RenderSqlWhereClause()
			{
				curItem = (FOptItem) items[ 0 ];
				switch( GetItemRenderAlgorithm( curItem ) )
				{
					case 1:
						ds.w.Write( "T0.КодСтатьиБюджета={0}", curItem.value );
						break;
					case 2:
						ds.w.Write( "T0.Parent={0}", curItem.value );
						break;
					case 3:
						ds.w.Write( "T0.КодСтатьиБюджета={0} OR T0.Parent={0}", curItem.value );
						break;
					case 4:
						ds.w.Write( "@RootL<=T0.L AND T0.R<=@RootR" );
						break;
					case 5:
						ds.w.Write( "@RootL<=T0.L AND T0.R<=@RootR" );
						break;
					case 6:
						ds.w.Write( "T0.Parent IS NULL" );
						break;
					default:
						ds.w.Write( "1=1" );
						break;
				}
			}


			protected override void SetUrlParameter( string parameter )
			{
				base.SetUrlParameter( parameter );
			}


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


			public RootOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "корневой ресурс";

				flags = FOptFlags.Fixed;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.ChildOf;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.ChildOf | FOptItemFlags.DirectChildOf;
			}
		}


		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодСтатьиБюджета" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код статьи бюджета";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		public class SearchTextOption : FOptText
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.СтатьяБюджета" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Статья бюджета похожа на ...";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public IDsOption IDs
		{
			get { return ids; }
		}

		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

		public RootOption Root
		{
			get { return root; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( " * FROM {0} T0", includeAllBLines ? "(SELECT КодСтатьиБюджета, СтатьяБюджета FROM vwСтатьиБюджета UNION SELECT 0 КодСтатьиБюджета, '<Все статьи>' СтатьяБюджета)" : "vwСтатьиБюджета" );
		}


		public override string GetID( System.Data.DataRow row )
		{
			return row[ "КодСтатьиБюджета" ].ToString();
		}


		public override string GetName( System.Data.DataRow row )
		{
			return row.IsNull( "СтатьяБюджета" ) ? "" : (string) row[ "СтатьяБюджета" ];
		}


		public DsoBudgetLine() : base( Kesco.Lib.Web.DataObjectModel.Env.BLines )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
			root = new RootOption( this, "root" );
		}
	}
}