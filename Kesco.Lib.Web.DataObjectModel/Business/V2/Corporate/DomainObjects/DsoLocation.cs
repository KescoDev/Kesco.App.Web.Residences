using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;
using System;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoLocation : Kesco.Lib.Web.DBManager.DSO
	{
		#region OptionClasses

        public class LocationOpenOption : FOpt
        {
            #region SQL

            public override bool RenderSqlPrepClause()
            {
                if (!base.RenderSqlPrepClause()) return false;

                return true;
            }


            public override void RenderSqlWhereClause()
            {
                ds.w.Write("NOT EXISTS(SELECT * FROM vwРасположения Parent WHERE T0.L >= Parent.L AND T0.R <= Parent.R AND Parent.Закрыто = 1)");
            }

            #endregion

            public LocationOpenOption(Kesco.Lib.Web.DBManager.DSO filter, String id)
                : base(filter, id)
            {
                flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
            }
        }

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private void x( int i, string s )
			{
				if( i > 0 ) ds.w.Write( " OR " );
				ds.w.Write( s, curItem.value );
			}


			protected override void RenderSqlWhereClauseItem()
			{
				int i = 0;

				if( ( curItem.flags & FOptItemFlags.IsNull ) == FOptItemFlags.IsNull ) x( i++, "T0.КодРасположения IS NULL" );
				if( ( curItem.flags & FOptItemFlags.Equals ) == FOptItemFlags.Equals ) x( i++, "T0.КодРасположения={0}" );
				if( ( curItem.flags & FOptItemFlags.Less ) == FOptItemFlags.Less ) x( i++, "T0.КодРасположения<{0}" );
				if( ( curItem.flags & FOptItemFlags.More ) == FOptItemFlags.More ) x( i++, "T0.КодРасположения>{0}" );
				if( ( curItem.flags & FOptItemFlags.EqualsOrLess ) == FOptItemFlags.EqualsOrLess ) x( i++, "T0.КодРасположения<={0}" );
				if( ( curItem.flags & FOptItemFlags.EqualsOrMore ) == FOptItemFlags.EqualsOrMore ) x( i++, "T0.КодРасположения>={0}" );
				if( ( curItem.flags & FOptItemFlags.NotEquals ) == FOptItemFlags.NotEquals ) x( i++, "T0.КодРасположения<>{0}" );

				if( ( curItem.flags & FOptItemFlags.DirectChildOf ) == FOptItemFlags.DirectChildOf )
					if( curItem.IsNull ) x( i++, "T0.Parent IS NULL" );
					else x( i++, "T0.Parent={0}" );
				if( ( curItem.flags & FOptItemFlags.DirectParentOf ) == FOptItemFlags.DirectParentOf )
                    if (!curItem.IsNull) x(i++, "T0.КодРасположения IN (SELECT Parent FROM vwРасположения Расположения WHERE КодРасположения={0})");
			}


			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодРасположения" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код расположения";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.IsNull | FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More |
					FOptItemFlags.ChildOf | FOptItemFlags.DirectChildOf | FOptItemFlags.ParentOf | FOptItemFlags.DirectParentOf;
			}
		}


		public class RootOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private string id2 = "workplaceRoot";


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
                        ds.w.WriteLine("SELECT @RootL=L, @RootR=R FROM vwРасположения Расположения WHERE КодРасположения={0}", item.value);
						break;

					default:
						return false;
				}
				return true;
			}


			public override void RenderSqlWhereClause()
			{
				//КодРесурса=X
				//Parent=X OR КодРесурса=X
				//Parent=X

				//RootL<=L AND RootR<=R
				//RootL<L AND RootR<R

				curItem = (FOptItem) items[ 0 ];
				switch( GetItemRenderAlgorithm( curItem ) )
				{
					case 1:
						ds.w.Write( "T0.КодРасположения={0}", curItem.value );
						break;
					case 2:
						ds.w.Write( "T0.Parent={0}", curItem.value );
						break;
					case 3:
						ds.w.Write( "T0.КодРасположения={0} OR T0.Parent={0}", curItem.value );
						break;

					case 4:
						ds.w.Write( "@RootL<T0.L AND T0.R<@RootR" );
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
				description = "корневое расположения";

				flags = FOptFlags.Fixed;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.ChildOf;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.ChildOf | FOptItemFlags.DirectChildOf;
			}
		}


//		public class SearchTextOption:FOptText
//		{
//			bool checkID = false;
//			int wordsCount;
//			const int maxWordsCount = 5;
//			string[] words = new string[maxWordsCount];
//
//			protected override void RenderSqlLValue()
//			{
//				ds.w.Write("T0.РасположениеRL");
//			}
//
//
//			public override bool RenderSqlPrepClause()
//			{
//				MatchCollection m = wordPattern.Matches(Text);
//
//				for(wordsCount=0;wordsCount<m.Count&&wordsCount<maxWordsCount;wordsCount++)
//					words[wordsCount]=m[wordsCount].Value;
//
//				checkID = wordsCount==1 && Regex.IsMatch(words[0],"^\\d{1,6}$");
//				return base.RenderSqlPrepClause ();
//			}
//
//
//			public override void RenderSqlWhereClause()
//			{
//				if(checkID) ds.w.Write("\n(T0.КодРасположения = {0} OR ", words[0]);
//				base.RenderSqlWhereClause ();
//				if(checkID) ds.w.Write(")");
//			}
//
//
//			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  filter, string id):base(filter,id)
//			{
//				rl=true;
//				description="наименование расположения";
//
//				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.WordsBeginWith|FOptFlags.WordsContain;
//			}
//		}

		public class SearchTextOption : FOptText
		{
			private int wordsCount;
			private const int maxWordsCount = 6;

//			public override bool RenderSqlPrepClause()
//			{
//				MatchCollection m = wordPattern.Matches(Text);
//
//				for(wordsCount=0;wordsCount<m.Count&&wordsCount<maxWordsCount;wordsCount++)
//					words2[wordsCount]=m[wordsCount].Value;
//
//				checkID = wordsCount==1 && Regex.IsMatch(words2[0],"^\\d{1,6}$");
//				return base.RenderSqlPrepClause ();
//			}


//			public override bool RenderSqlPrepClause()
//			{
//				if(!base.RenderSqlPrepClause()||
//					Text.Equals("")
//					) return false;
//
//				if (!Regex.IsMatch(Text,"^\\d+$"))
//					ds.w.Write(@"
//		declare @ter nvarchar(100)
//		SET @ter=dbo.fn_ReplaceRusLat(dbo.fn_ReplaceKeySymbols(N'{0}'))
//		",SqlEscape(Text));
//
//				return true;
//			}


			public override void RenderSqlWhereClause()
			{
				if( Regex.IsMatch( Text, "^\\d+$" ) )
					ds.w.Write( @"
						(
							T0.КодРасположения={0}
						)", SqlEscape( Text ) );
				else
				{
					MatchCollection m = wordPattern.Matches( Text );

					ds.w.Write( "(" );
					for( wordsCount = 0; wordsCount < m.Count && wordsCount < maxWordsCount; wordsCount++ )
					{
						if( wordsCount > 0 ) ds.w.Write( " AND " );
						ds.w.Write( "(dbo.fn_ReplaceRusLat(T0.РасположениеPath1) LIKE '%'+dbo.fn_ReplaceRusLat('" + SqlEscape( m[ wordsCount ].Value ) + "')+'%')" );
					}

					ds.w.Write( ")" );
				}
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "наименование расположения";

				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.WordsBeginWith | FOptFlags.WordsContain;
			}
		}


		public class WorkPlaceOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.РабочееМесто" );
			}


			public override void SaveToUrl( ref string url )
			{
				Match m = Regex.Match( url, "(\\?|&|^)(_?)WorkPlace=([^&]{0,})(&|$)", RegexOptions.IgnoreCase );
				if( m.Success ) url = url.Remove( m.Groups[ 2 ].Index, m.Value.Length - m.Groups[ 1 ].Length );

				m = Regex.Match( url, "(\\?|&|^)(_?)hidemenu=([^&]{0,})(&|$)", RegexOptions.IgnoreCase );
				if( m.Success ) url = url.Remove( m.Groups[ 2 ].Index, m.Value.Length - m.Groups[ 1 ].Length );

				string s = "";
				s += Fixed ? "" : "_";
				s += "WorkPlace";
				s += "=";
				s += "1";
				url += "&" + s + "&hidemenu=1";
			}


			public WorkPlaceOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "рабочее место";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}


		public class EmployeeOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T1.КодСотрудника" );
			}


			public EmployeeOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "сотрудник";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		private RootOption root;
		private WorkPlaceOption workPlace;
		private EmployeeOption employee;
        private LocationOpenOption locationOpen;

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

		public WorkPlaceOption WorkPlace
		{
			get { return workPlace; }
		}


		public EmployeeOption Employee
		{
			get { return employee; }
		}

        public LocationOpenOption LocationOpen
        {
            get { return locationOpen; }
        }


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT DISTINCT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine( " T0.* FROM vwРасположения T0 " );
			if( Employee.Enabled ) w.Write( " LEFT JOIN РабочиеМеста T1 ON T0.КодРасположения=T1.КодРасположения " );
            w.WriteLine(" WHERE T0.Закрыто = 0 ");
		}


        public override string GetID( System.Data.DataRow row )
		{
			return row[ "КодРасположения" ].ToString();
		}


		public override string GetName( System.Data.DataRow row )
		{
            return row.IsNull("Расположение") ? "" : row["РасположениеPath1"].ToString();
            //return row.IsNull("Расположение") ? "" : row["РасположениеPath1"].ToString().Replace("/", "/ ");
            //return row.IsNull("Расположение")?"":GetFullPath(row["КодРасположения"].ToString(),row["Расположение"].ToString());
		}


//		string GetFullPath(string _id, string _name)
//		{
//			DataTable dt=new DataTable();
//			Kesco.Lib.Web.DataObjectModel.Env.Corporate.Find("SELECT  dbo.fn_Tree_Расположения_FullPath(" + _id + ",1)",dt);
//			if (dt.Rows.Count==1) return dt.Rows[0][0].ToString();
//			return _name;
//		}


		public DsoLocation() : base( Kesco.Lib.Web.DataObjectModel.Env.Corporate )
		{
			ids = new IDsOption( this, "ids" );
			searchText = new SearchTextOption( this, "search" );
			root = new RootOption( this, "root" );
			workPlace = new WorkPlaceOption( this, "workPlace" );
			employee = new EmployeeOption( this, "employee" );
            locationOpen = new LocationOpenOption(this, "locationOpen");
		}

	}
}