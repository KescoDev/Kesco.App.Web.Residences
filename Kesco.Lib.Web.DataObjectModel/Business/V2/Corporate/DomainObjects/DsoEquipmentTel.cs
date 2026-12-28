using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoEquipmentTel : Kesco.Lib.Web.DBManager.DSO
	{
		#region OptionClasses

		public class IDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.КодОборудования" );
			}


			public IDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код оборудования";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}


		public class SearchTextOption : FOptText
		{
			private int wordsCount;
			private const int maxWordsCount = 3;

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
//
			public override void RenderSqlWhereClause()
			{
				if( Regex.IsMatch( Text, "^\\d+$" ) )
					ds.w.Write( @"
						(							
							{0} IN (T0.КодОборудования, T0.КодОборудованияПодключения)
						)", SqlEscape( Text ) );
				else
				{
					MatchCollection m = wordPattern.Matches( Text );

					ds.w.Write( "(" );
					for( wordsCount = 0; wordsCount < m.Count && wordsCount < maxWordsCount; wordsCount++ )
					{
						if( wordsCount > 0 ) ds.w.Write( " AND " );
						ds.w.Write( "(dbo.fn_ReplaceRusLat(T0.МодельОборудования+T0.РасположениеPath+' '+T0.SN) LIKE '%'+dbo.fn_ReplaceRusLat('" + SqlEscape( m[ wordsCount ].Value ) + "')+'%')" );
					}

					ds.w.Write( ")" );
				}
			}


			public SearchTextOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "Модель";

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


		private int telType = 0, telStation = 0, telSocket = 0, employee = 0, telID = 0;

		public int Socket
		{
			set { telSocket = value; }
			get { return telSocket; }
		}

		public int Employee
		{
			set { employee = value; }
			get { return employee; }
		}

		public int Station
		{
			set { telStation = value; }
			get { return telStation; }
		}

		public int TelType
		{
			set { telType = value; }
			get { return telType; }
		}

		public int TelID
		{
			set { telID = value; }
			get { return telID; }
		}


		

		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );

			w.WriteLine( @" T0.* FROM fn_ОборудованиеДляТелНомера({0},{1},{2},{3},{4}) T0 ", TelType, Station, Socket, Employee, TelID );
		}


		public override string GetID( System.Data.DataRow row )
		{
			
			return string.Format("{0};{1}", row[ "КодОборудования" ].ToString(), 
											row["КодОборудованияПодключения"].Equals(System.DBNull.Value)?"":row[ "КодОборудованияПодключения"].ToString());
		}

		

		public override string GetName( System.Data.DataRow row )
		{
			return row[ "МодельОборудования" ].ToString() + "; " + row[ "РасположениеPath" ].ToString() + " SN:" + row[ "SN" ].ToString();
		}


		public DsoEquipmentTel() : base( Kesco.Lib.Web.DataObjectModel.Env.Corporate )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
		}
	}
}