using System;
using System.Text;
using System.IO;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using Kesco.Lib.Web.Corporate;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Web.Entities;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Resources
{
	/// <summary>
	/// Объект поиска ресурсов
	/// </summary>
	public class DsoResource : Kesco.Lib.Web.DBManager.DSO
	{
		private bool isSlanciResource = false;

		public bool IsSlanciResource
		{
			get{ return isSlanciResource; }
			set{ isSlanciResource = value; }
		}

		private string sqlFromClause
		{
			get
			{
				if( !IsSlanciResource )
					return " FROM [Справочники]..[Ресурсы] T0 (nolock) ";
				else
					return @"
FROM (
	SELECT
		1 IsKesco,
		[КодРесурса],
		[РесурсРус],
		[РесурсЛат],
		[РесурсRL],
		[КодЕдиницыИзмерения],
		[КодВидаПодакцизногоТовара],
		[Точность],
		[СпецНДС],
		[Parent],
		[L],
		[R],
		[Изменил],
		[Изменено]
	FROM [Справочники]..[Ресурсы] (nolock)
	UNION
	SELECT
		0 IsKesco,
		1000000 - [КодРесурсаСланцы] [КодРесурса],
		РесурсСланцы [РесурсРус],
		'' [РесурсЛат],
		РесурсСланцыRL [РесурсRL],
		КодЕдИзмКеско [КодЕдиницыИзмерения],
		null [КодВидаПодакцизногоТовара],
		0 [Точность],	-- ???
		null [СпецНДС],
		КодГруппыКеско [Parent],
		null [L],
		null [R],
		null [Изменил],
		null [Изменено]
	FROM [Справочники]..[РесурсыСланцы] (nolock)
	WHERE [КодРесурсаКеско] IS NULL
) T0 ";
			}
		}

		#region классы опций

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private void x( int i, string s )
			{
				if( i > 0 )
					ds.w.Write( " OR " );
				ds.w.Write( s, curItem.value );
			}


			protected override void RenderSqlWhereClauseItem()
			{
				int i = 0;

				if( ( curItem.flags & FOptItemFlags.IsNull ) == FOptItemFlags.IsNull )
					x( i++, "T0.КодРесурса IS NULL" );
				if( ( curItem.flags & FOptItemFlags.Equals ) == FOptItemFlags.Equals )
					x( i++, "T0.КодРесурса={0}" );
				if( ( curItem.flags & FOptItemFlags.Less ) == FOptItemFlags.Less )
					x( i++, "T0.КодРесурса<{0}" );
				if( ( curItem.flags & FOptItemFlags.More ) == FOptItemFlags.More )
					x( i++, "T0.КодРесурса>{0}" );
				if( ( curItem.flags & FOptItemFlags.EqualsOrLess ) == FOptItemFlags.EqualsOrLess )
					x( i++, "T0.КодРесурса<={0}" );
				if( ( curItem.flags & FOptItemFlags.EqualsOrMore ) == FOptItemFlags.EqualsOrMore )
					x( i++, "T0.КодРесурса>={0}" );
				if( ( curItem.flags & FOptItemFlags.NotEquals ) == FOptItemFlags.NotEquals )
					x( i++, "T0.КодРесурса<>{0}" );

				if( ( curItem.flags & FOptItemFlags.DirectChildOf ) == FOptItemFlags.DirectChildOf )
					if( curItem.IsNull )
						x( i++, "T0.Parent IS NULL" );
					else
						x( i++, "T0.Parent={0}" );
				if( ( curItem.flags & FOptItemFlags.DirectParentOf ) == FOptItemFlags.DirectParentOf )
					if( !curItem.IsNull )
						x( i++, "T0.КодРесурса IN (SELECT Parent FROM Ресурсы (nolock) WHERE КодРесурса={0})" );
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодРесурса" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код ресурса";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.IsNull | FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More |
					FOptItemFlags.ChildOf | FOptItemFlags.DirectChildOf | FOptItemFlags.ParentOf | FOptItemFlags.DirectParentOf;
			}
		}


		public class RootOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private string id2 = "resourceRoot";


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
						ds.w.WriteLine( "SELECT @RootL=L, @RootR=R FROM Ресурсы (nolock) WHERE КодРесурса={0}", item.value );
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
						ds.w.Write( "T0.КодРесурса={0}", curItem.value );
						break;
					case 2:
						ds.w.Write( "T0.Parent={0}", curItem.value );
						break;
					case 3:
						ds.w.Write( "T0.КодРесурса={0} OR T0.Parent={0}", curItem.value );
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

				if( ds is DsoResource && ((DsoResource) ds).IsSlanciResource ) ds.w.Write( " OR T0.IsKesco=0" );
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


		public class CurrencyOption : FOpt
		{
			public override void RenderSqlWhereClause()
			{
				ds.w.Write( " EXISTS (SELECT 1 FROM Валюты WHERE КодРесурса = КодВалюты)" );
			}


			public CurrencyOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "валюта";
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class IsNotPersonOption : FOpt
		{
			public override void RenderSqlWhereClause()
			{
				ds.w.Write( " NOT EXISTS(SELECT * FROM РесурсыЛица T102 (nolock) WHERE T0.КодРесурса=T102.КодРесурса) " );
			}


			public IsNotPersonOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "ресурсы лица";
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
			}
		}


		public class SearchTextOption : FOptText
		{
			private bool checkID = false;
			private int wordsCount;
			private const int maxWordsCount = 5;
			private string[] wordsSearchString = new string[maxWordsCount];


			protected override void RenderSqlLValue()
			{
				ds.w.Write( " T0.РесурсRL " );
			}


			public override bool RenderSqlPrepClause()
			{
				MatchCollection m = wordPattern.Matches( Text );

				for( wordsCount = 0; wordsCount < m.Count && wordsCount < maxWordsCount; wordsCount++ )
					wordsSearchString[ wordsCount ] = m[ wordsCount ].Value;

				checkID = wordsCount == 1 && Regex.IsMatch( wordsSearchString[ 0 ], "^\\d{1,6}$" );

				bool res = base.RenderSqlPrepClause();

				if( res && words != null && words.Count > 0 )
				{
					string declareVars = "DECLARE ", setVars = "SELECT ";
					for( int i = 0; i < words.Count; i++ )
					{
						declareVars += String.Format("@s{0} nvarchar(60), ", i);
						setVars += String.Format("@s{0} = Инвентаризация.dbo.fn_ReplaceRusLat(Инвентаризация.dbo.fn_ReplaceKeySymbols(Инвентаризация.dbo.fn_SplitWords({1}))), ", i, Entity.GetSqlLiteral(words[i].Value));
					}
					ds.w.WriteLine( declareVars.TrimEnd(new char[]{',',' '}) );
					ds.w.WriteLine( setVars.TrimEnd(new char[]{',',' '}) );
				}

				return res;
			}


			public override void RenderSqlWhereClause()
			{
				if( checkID ) ds.w.Write( "\n(T0.КодРесурса = {0} OR ", wordsSearchString[ 0 ] );
				base.RenderSqlWhereClause();
				if( checkID ) ds.w.Write( ")" );
			}


			protected override void RenderSqlWhereClause_WordsBeginWith()
			{
				for (int i = 0; i < words.Count; i++)
				{
					if (i > 0) ds.w.Write(" AND ");

					ds.w.Write("' '+");
					RenderSqlLValue();

					ds.w.Write(" LIKE '% ' + @s{0} + '%'", i);
				}
			}


			protected override void RenderSqlWhereClause_WordsContain()
			{
				for (int i = 0; i < words.Count; i++)
				{
					if (i > 0) ds.w.Write(" AND ");

					RenderSqlLValue();

					ds.w.Write(" LIKE '%' + @s{0} + '%'", i);
				}
			}

			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				rl = true;
				description = "наименование ресурса";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.WordsBeginWith | FOptFlags.WordsContain;
			}
		}

		#endregion

		protected IDsOption ids;
		protected SearchTextOption searchText;
		protected RootOption root;
		protected CurrencyOption currency;
		protected IsNotPersonOption isNotPerson;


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

		public CurrencyOption Currency
		{
			get { return currency; }
		}

		public IsNotPersonOption IsNotPerson
		{
			set { isNotPerson = value; }
			get { return isNotPerson; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( " * " + sqlFromClause );
		}


		public override string GetID( System.Data.DataRow row )
		{
			return row[ "КодРесурса" ].ToString();
		}


		public override string GetName( System.Data.DataRow row )
		{
			return row.IsNull( "РесурсРус" ) ? "" : (string) row[ "РесурсРус" ];
		}


		private int isCriteriaAnd;
		private string personList;

		private bool isShortSelect;


		public bool IsShortSelect
		{
			set { isShortSelect = value; }
			get { return isShortSelect; }
		}

		public int IsCriteriaAnd
		{
			set { isCriteriaAnd = value; }
			get { return isCriteriaAnd; }
		}

		public string PersonList
		{
			get { return personList; }
			set { personList = value; }
		}


		private void OrderByLoc( TextWriter w )
		{
			if( isShortSelect )
			{
				ContextParams contex = new ContextParams();
				if( contex.IsRusLocal )
					w.WriteLine( " ORDER BY {0}T0.РесурсРус ASC", IsSlanciResource ? "T0.IsKesco DESC, " : "" );
				else
					w.WriteLine( " ORDER BY {0}T0.РесурсЛат ASC", IsSlanciResource ? "T0.IsKesco DESC, " : "" );
			}
			else
				w.WriteLine( " ORDER BY {0}T0.L ASC", IsSlanciResource ? "T0.IsKesco DESC, " : "" );
		}


		private string GetIDsList()
		{
			string idsList = string.Empty;

			for( int i = 0; i < IDs.Count; i++ )
				idsList = string.Format( "{0}{1}{2}", idsList, ( i != 0 ? "," : string.Empty ), IDs.GetItemValue( i ) );

			return idsList;
		}


		public override void RenderCmdText()
		{
			FOpt opt;
			StringBuilder rootQuery = new StringBuilder();

			if( Root.Count > 1 )
			{
				rootQuery.Append( "DECLARE @RootPersons TABLE(ResID int) " );
				rootQuery.Append( "INSERT @RootPersons " );
				for( int i = 0; i < Root.Count; i++ )
				{
					if( i != 0 )
						rootQuery.Append( "UNION " );
					rootQuery.Append( string.Format( "SELECT {0} ", Root.GetItemValue( i ) ) );
				}
				w.Write( rootQuery.ToString() );
			}

			RenderSqlPrepClause();
			int n = opts2render.Count;

			if( PersonList == null || PersonList == string.Empty || IsCriteriaAnd == -1 )
			{
				w.Write( "SELECT {0}T0.* ", IsShortSelect ? "TOP " + MaxRecords + " " : "" );
				w.WriteLine( sqlFromClause );
				if( Root.Count > 1 )
				{
					w.Write( @", [Справочники]..[Ресурсы] T1 (nolock)
	{0} JOIN @RootPersons T12 ON T1.[КодРесурса] = T12.[ResID]
WHERE ( {1}T1.L <= T0.L AND T1.R >= T0.R )",
						IsSlanciResource ? "LEFT " : "INNER ",
						IsSlanciResource ? "T0.IsKesco = 0 OR " : "" );
				}
				else
				{
					if( n > 0 || IDs.Count > 0 )
						w.Write( @"
WHERE " );
				}
				if( IDs.Count > 0 )
				{
					w.Write( string.Format( "{0} T0.КодРесурса IN({1})", ( Root.Count > 1 ? "AND" : string.Empty ), GetIDsList() ) );
				}

				for( int i = 0; i < n; i++ )
				{
					if( i > 0 || Root.Count > 1 || IDs.Count > 0 )
						w.Write( "AND " );
					opt = (FOpt) opts2render[ i ];
					if( n > 1 ) w.Write( "(" );
					opt.RenderSqlWhereClause();
					if( n > 1 ) w.Write( ")" );
				}
				OrderByLoc( w );

				return;
			}

			if( IsCriteriaAnd == 0 )
			{
				w.Write( "SELECT {0}T0.* ", IsShortSelect ? "TOP " + MaxRecords + " " : "" );
				w.WriteLine( sqlFromClause );

				if( Root.Count > 1 )
				{
					w.Write( @", [Справочники]..[Ресурсы] T17 (nolock)
	{0} JOIN @RootPersons T12 ON T17.[КодРесурса] = T12.[ResID]
WHERE ( {1}T17.L <= T0.L AND T17.R >= T0.R ) AND ",
						IsSlanciResource ? "LEFT " : "INNER ",
						IsSlanciResource ? "T0.IsKesco = 0 OR " : "" );
				}
				else
					w.Write( @"
WHERE " );
				w.Write( string.Format( " ( {0}EXISTS(SELECT * FROM РесурсыЛица T1 (nolock) WHERE T0.КодРесурса=T1.КодРесурса AND КодЛица IN({1})) ) ",
					IsSlanciResource ? "T0.IsKesco = 0 OR " : "",
					PersonList ) );
				if( IDs.Count > 0 )
					w.Write( string.Format( "AND T0.КодРесурса IN({0})", GetIDsList() ) );
				for( int i = 0; i < n; i++ )
				{
					w.Write( " AND " );
					opt = (FOpt) opts2render[ i ];
					if( n > 1 ) w.Write( "(" );
					opt.RenderSqlWhereClause();
					if( n > 1 ) w.Write( ")" );
				}
				OrderByLoc( w );
			}
			else
			{
				w.Write( @"
DECLARE @Persons TABLE(PersonID int)
DECLARE @Resources TABLE(ResourceID int, PersonID int)
INSERT @Persons " );
				StringCollection persons = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection( PersonList );
				for( int i = 0; i < persons.Count; i++ )
				{
					if( i != 0 )
						w.Write( " UNION " );

					w.Write( string.Format( " SELECT {0} ", persons[ i ] ) );
				}

				w.Write( @"
INSERT @Resources
SELECT T2.КодРесурса, Лица.PersonID
FROM @Persons Лица
	LEFT JOIN [Справочники]..[РесурсыЛица] T1 ON Лица.PersonID = T1.[КодЛица]
	LEFT JOIN [Справочники]..[Ресурсы] T2 (nolock) ON T2.[КодРесурса] = T1.[КодРесурса] " );

				w.Write( @"
SELECT {0}
	{1} T0.[КодРесурса], T0.[РесурсРус], T0.[РесурсЛат], T0.[РесурсRL], T0.[КодЕдиницыИзмерения], T0.[Точность],
	T0.[СпецНДС], T0.[КодВидаПодакцизногоТовара], T0.Parent, T0.L, T0.R, T0.[Изменил], T0.[Изменено]
{2}
	LEFT JOIN @Resources T2 ON T0.КодРесурса = T2.ResourceID ",
					IsShortSelect ? "TOP " + MaxRecords + " " : "",
					IsSlanciResource ? "T0.IsKesco, ": "",
					sqlFromClause );

				if( Root.Count > 1 )
				{
					w.Write( @", [Справочники]..[Ресурсы] T17 (nolock)
	{0} JOIN @RootPersons T12 ON T17.[КодРесурса] = T12.[ResID]
WHERE ( {1}T17.L <= T0.L AND T17.R >= T0.R ) AND ",
						IsSlanciResource ? "LEFT " : "INNER ",
						IsSlanciResource ? "T0.IsKesco = 0 OR ": "");
				}
				else
					w.Write( "WHERE " );
				w.Write( "( {0}T0.КодРесурса IN (SELECT ResourceID FROM @Resources) )",
					IsSlanciResource ? "T0.IsKesco = 0 OR ": "" );
				if( IDs.Count > 0 )
					w.Write( string.Format( "AND T0.КодРесурса IN({0})", GetIDsList() ) );
				for( int i = 0; i < n; i++ )
				{
					w.Write( " AND " );
					opt = (FOpt) opts2render[ i ];
					if( n > 1 ) w.Write( "(" );
					opt.RenderSqlWhereClause();
					if( n > 1 ) w.Write( ")" );
				}
				w.Write( @"
GROUP BY
	{0}T0.[КодРесурса], T0.[РесурсРус], T0.[РесурсЛат], T0.[РесурсRL], T0.[КодЕдиницыИзмерения], T0.[Точность],
	T0.[СпецНДС], T0.[КодВидаПодакцизногоТовара], T0.Parent, T0.L, T0.R, T0.[Изменил], T0.[Изменено]
HAVING {1}COUNT(T2.ResourceID) = {2}",
					IsSlanciResource ? "T0.IsKesco, " : "",
					IsSlanciResource ? "T0.IsKesco = 0 OR " : "",
					persons.Count );
				OrderByLoc( w );
			}
		}


		public DsoResource() : base( Kesco.Lib.Web.DataObjectModel.Env.Resources )
		{
			ids = new IDsOption( this, "ids" );
			searchText = new SearchTextOption( this, "search" );
			root = new RootOption( this, "root" );
			currency = new CurrencyOption( this, "currency" );
			isNotPerson = new IsNotPersonOption( this, "isnotperson" );
		}
	}
}