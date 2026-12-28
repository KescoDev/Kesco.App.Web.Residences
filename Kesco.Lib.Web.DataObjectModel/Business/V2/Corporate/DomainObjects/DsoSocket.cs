using System.Data;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoSocket : Kesco.Lib.Web.DBManager.DSO
	{
		#region OptionClasses

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодРозетки" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код роли";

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

//				if (!Regex.IsMatch(Text,"^\\d+$"))
				ds.w.Write( @"
		declare @ter nvarchar(100)
		SET @ter=dbo.fn_ReplaceRusLat(dbo.fn_ReplaceKeySymbols(N'{0}'))
		", SqlEscape( Text ) );

				return true;
			}


			public override void RenderSqlWhereClause()
			{
//				if (Regex.IsMatch(Text,"^\\d+$"))
//					ds.w.Write(@"
//						(
//							T0.КодРозетки={0}
//						)",SqlEscape(Text));
//				else
				ds.w.Write( @"
						(
							(dbo.fn_ReplaceRusLat(T0.Розетка) LIKE @ter+'%')
						)" );
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Розетка";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class SocketFreeOption : FOpt
		{
			private string id2 = "StoreActual";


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


			private int socketInclude = -1;

			public int SocketInclude
			{
				set { socketInclude = value; }
				get { return socketInclude; }
			}


			public override void RenderSqlWhereClause()
			{
				//	if(Inverse) ds.w.Write(" NOT");
				if( SocketInclude != -1 )
					ds.w.Write( "(T0.КодРозетки=" + socketInclude + @" OR  NOT (EXISTS (SELECT * FROM vwТелефонныеНомераИзменение WHERE КодРозетки = T0.КодРозетки) 
						 OR EXISTS (SELECT * FROM vwЛокальнаяСеть    WHERE КодРозетки = T0.КодРозетки)))" );
				else
					ds.w.Write( @" NOT (EXISTS (SELECT * FROM vwТелефонныеНомераИзменение WHERE КодРозетки = T0.КодРозетки) 
						 OR EXISTS (SELECT * FROM vwЛокальнаяСеть    WHERE КодРозетки = T0.КодРозетки))" );
			}


			public SocketFreeOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "розетка не используется"; //(нигде не используется)

				flags = FOptFlags.None;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.None;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class SocketAliveOption : FOpt
		{
			private string id2 = "StoreActual";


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


			private int socketInclude = -1;

			public int SocketInclude
			{
				set { socketInclude = value; }
				get { return socketInclude; }
			}


			public override void RenderSqlWhereClause()
			{
				//if(Inverse) ds.w.Write(" NOT");
				ds.w.Write( @" (T0.Работает = 1)" );
			}


			public SocketAliveOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "розетка не используется"; //(нигде не используется)

				flags = FOptFlags.None;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.None;
				itemFlagsMask = FOptItemFlags.None;
			}
		}


		public class LocationSocketOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private void x( int i, string s )
			{
				if( i > 0 ) ds.w.Write( " OR " );
				ds.w.Write( s, curItem.value );
			}


			protected override void RenderSqlWhereClauseItem()
			{
				int i = 0;

				if( ( curItem.flags & FOptItemFlags.ChildOf ) == FOptItemFlags.ChildOf )
				{
					if( !curItem.IsNull ) x( i++, @"
EXISTS(SELECT Child.* FROM vwРасположения Parent 
				INNER JOIN vwРасположения Child ON Parent.L<=Child.L AND Parent.R>=Child.R
		WHERE Parent.КодРасположения={0} AND Child.КодРасположения=T0.КодРасположения)" );
				}
				else if( ( curItem.flags & FOptItemFlags.Equals ) == FOptItemFlags.Equals )
				{
					if( !curItem.IsNull ) x( i++, @"T0.КодРасположения = {0}" );
				}
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодРозетки" );
			}


			private string id2 = "root";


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


			public LocationSocketOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "код расположения"; //(нигде не используется)

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.ChildOf;
			}
		}

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		private LocationSocketOption locationSocket;
		private SocketFreeOption socketFree;
		private SocketAliveOption socketAlive;

		public LocationSocketOption LocationSocket
		{
			get { return locationSocket; }
		}

		public SocketFreeOption SocketFree
		{
			get { return socketFree; }
		}

		public SocketAliveOption SocketAlive
		{
			get { return socketAlive; }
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
			w.WriteLine( @" T0.* FROM vwРозетки T0 " );
		}


		public override string GetID( DataRow row )
		{
			return row[ "КодРозетки" ].ToString();
		}


		public override string GetName( DataRow row )
		{
			return row.IsNull( "Розетка" ) ? "" : (string) row[ "Розетка" ];
		}


		public DsoSocket() : base( Env.Corporate )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
			locationSocket = new LocationSocketOption( this, "locationSocket" );
			socketFree = new SocketFreeOption( this, "socketFree" );
			socketAlive = new SocketAliveOption( this, "socketAlive" );
		}
	}
}