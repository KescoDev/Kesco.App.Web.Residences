using System.Text.RegularExpressions;
using Kesco.Lib.Web.DBManager;

namespace Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate
{
	public class DsoEquipment : Kesco.Lib.Web.DBManager.DSO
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
                
                if ( !Regex.IsMatch( Text, "^\\d+$" ) )
					ds.w.Write( @"
		DECLARE @ter nvarchar(100)
		SET @ter=N'{0}'
", SqlEscape( Text.Trim() ) );

				return true;
			}


			public override void RenderSqlWhereClause()
			{
                if (Regex.IsMatch(Text, "^\\d+$"))
                    ds.w.Write(@"
						(
							T0. одќборудовани€={0} 
                            {1}
						)", SqlEscape(Text), Text.Length > 5 ? $" OR T0.SN LIKE '{SqlEscape(Text)}%'" : "");
                else
                    ds.w.Write(@"
						(
							SN LIKE @ter+'%'
							OR T0.“ипќборудовани€ LIKE @ter+'%'
							OR T0.ћодельќборудовани€ LIKE @ter+'%'
							OR (»нвентарныйЌомер IS NOT NULL AND »нвентарныйЌомер LIKE @ter+'%')

						)");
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


		public class ArendatorOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private void x( int i, string s )
			{
				if( i > 0 ) ds.w.Write( " OR " );
				ds.w.Write( s, curItem.value );
			}


			protected override void RenderSqlWhereClauseItem()
			{
				int i = 0;

				if( ( curItem.flags & FOptItemFlags.Equals ) == FOptItemFlags.Equals )
					if( !curItem.IsNull ) x( i++, @"T0. одЋицајрендатора={0}" );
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


			public ArendatorOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код организации";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}


		public class OwnerOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private void x( int i, string s )
			{
				if( i > 0 ) ds.w.Write( " OR " );
				ds.w.Write( s, curItem.value );
			}


			public override void SaveToUrl( ref string url )
			{
				if( items.Count > 0 )
					url += "&" + this.ID + "=" + ( (FOptItem) items[ 0 ] ).value;
			}


			protected override void RenderSqlWhereClauseItem()
			{
				int i = 0;

				if( ( curItem.flags & FOptItemFlags.Equals ) == FOptItemFlags.Equals )
					if( !curItem.IsNull ) x( i++, @"T0. одЋица¬ладельца={0}" );
			}


			public OwnerOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код лица владельца оборудовани€";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}


		public class LocationOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private void x( int i, string s )
			{
				if( i > 0 ) ds.w.Write( " OR " );
				ds.w.Write( s, curItem.value );
			}


			protected override void RenderSqlWhereClauseItem()
			{
				int i = 0;

				if( ( curItem.flags & FOptItemFlags.Equals ) == FOptItemFlags.Equals )
					if( !curItem.IsNull ) x( i++, @"T0. од–асположени€={0}" );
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


			public LocationOption( Kesco.Lib.Web.DBManager.DSO ds, string id ) : base( ds, id )
			{
				description = "код расположени€"; //(нигде не используетс€)

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}


		public class EmployeeOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			private void x( int i, string s )
			{
				if( i > 0 ) ds.w.Write( " OR " );
				ds.w.Write( s, curItem.value );
			}


			protected override void RenderSqlWhereClauseItem()
			{
				int i = 0;

				if( ( curItem.flags & FOptItemFlags.Equals ) == FOptItemFlags.Equals )
					if( !curItem.IsNull ) x( i++, @"T0. од—отрудника={0}" );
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


			public EmployeeOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код сотрудника";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals;
			}
		}

		#endregion

		private IDsOption ids;
		private SearchTextOption searchText;
		private TypeOption type;
		private EmployeeOption employee;
		private ArendatorOption arendator;
		private OwnerOption owner;
		private LocationOption location;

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

		public EmployeeOption Employee
		{
			get { return employee; }
		}

		public LocationOption Location
		{
			get { return location; }
		}

		public ArendatorOption Arendator
		{
			get { return arendator; }
		}

		public OwnerOption Owner
		{
			get { return owner; }
		}


		protected override void RenderSqlSelectClause()
		{
			w.Write( "SELECT" );
			if( maxRecords > 0 ) w.Write( " TOP {0}", startRecord + maxRecords );
			w.WriteLine(@" T0.* 
FROM 
(SELECT	vwќборудование. одќборудовани€, SN, 
	ћоделиќборудовани€. одћоделиќборудовани€, ћодельќборудовани€,  
	“ипыќборудовани€. од“ипаќборудовани€,  “ипыќборудовани€.“ипќборудовани€, 
	vwќборудование. одЋицајрендатора, vwќборудование. одЋица¬ладельца,
	ќборудование–асположение. од–асположени€,
	ќборудование—отрудников. од—отрудника,
	»нвентарныйЌомер
FROM	vwќборудование INNER JOIN 
	ћоделиќборудовани€ ON vwќборудование. одћоделиќборудовани€ = ћоделиќборудовани€. одћоделиќборудовани€  INNER JOIN 
	“ипыќборудовани€ ON “ипыќборудовани€. од“ипаќборудовани€ = ћоделиќборудовани€. од“ипаќборудовани€ LEFT JOIN 
	(SELECT * FROM ќборудование–асположение 
		WHERE NOT EXISTS(SELECT * FROM ќборудование–асположение X 
					#WHERE ќборудование–асположение. одќборудовани€ = X. одќборудовани€ AND X.ќт>ќборудование–асположение.ќт)
	) ќборудование–асположение ON ќборудование–асположение. одќборудовани€ = vwќборудование. одќборудовани€ LEFT JOIN
	(SELECT * FROM ќборудование—отрудников #WHERE ƒо IS NULL) ќборудование—отрудников ON ќборудование—отрудников. одќборудовани€ = vwќборудование. одќборудовани€ LEFT JOIN
	(SELECT * FROM ќборудованиеЅух”чета #WHERE ƒо IS NULL) ќборудованиеЅух”чета ON ќборудованиеЅух”чета. одќборудовани€ = vwќборудование. одќборудовани€
WHERE vwќборудование.—писано IS NULL
) T0
");
		}


		public override string GetID( System.Data.DataRow row )
		{
			return row[ " одќборудовани€" ].ToString();
		}


		public override string GetName( System.Data.DataRow row )
		{
			return "[" + row[ " одќборудовани€" ] + "] " + row[ "“ипќборудовани€" ] + " " + row[ "ћодельќборудовани€" ] + ( row[ "SN" ].ToString().Length > 0 ? " SN:" + row[ "SN" ] : "" );
		}


		public DsoEquipment() : base( Kesco.Lib.Web.DataObjectModel.Env.Corporate )
		{
			ids = new IDsOption( this, "id" );
			searchText = new SearchTextOption( this, "search" );
			type = new TypeOption( this, "type" );
			arendator = new ArendatorOption( this, "arendator" );
			owner = new OwnerOption( this, "kodlitsavladeltsa" );
			employee = new EmployeeOption( this, "employee" );
			location = new LocationOption( this, "location" );

            
		}
	}
}